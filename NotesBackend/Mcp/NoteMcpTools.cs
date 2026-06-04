using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using NotesBackend.Services;

namespace NotesBackend.Mcp;

[McpServerToolType]
public sealed class NoteMcpTools
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    [McpServerTool(Name = "create_note")]
    [Description("Creates a note with a title and markdown/plain-text content.")]
    public static async Task<string> CreateNote(
        INoteRepository notes,
        [Description("The note title.")] string title,
        [Description("The note body. Markdown is accepted.")] string content,
        CancellationToken cancellationToken)
    {
        var note = await notes.CreateAsync(title, content, cancellationToken);
        return JsonSerializer.Serialize(note, JsonOptions);
    }

    [McpServerTool(Name = "list_notes")]
    [Description("Lists notes ordered by last update date, newest first.")]
    public static async Task<string> ListNotes(INoteRepository notes, CancellationToken cancellationToken)
    {
        var result = await notes.ListAsync(cancellationToken);
        return JsonSerializer.Serialize(result, JsonOptions);
    }

    [McpServerTool(Name = "search_notes")]
    [Description("Searches notes by title or content.")]
    public static async Task<string> SearchNotes(
        INoteRepository notes,
        [Description("Text to search in note titles and bodies.")] string query,
        CancellationToken cancellationToken)
    {
        var result = await notes.SearchAsync(query, cancellationToken);
        return JsonSerializer.Serialize(result, JsonOptions);
    }

    [McpServerTool(Name = "delete_note")]
    [Description("Deletes a note by ID. Returns whether it was deleted.")]
    public static async Task<string> DeleteNote(
        INoteRepository notes,
        [Description("The note ID to delete.")] string id,
        CancellationToken cancellationToken)
    {
        var deleted = await notes.DeleteAsync(id, cancellationToken);
        return deleted ? $"Deleted note {id}." : $"Note {id} was not found.";
    }
}
