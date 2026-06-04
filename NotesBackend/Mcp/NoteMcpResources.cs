using System.ComponentModel;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using NotesBackend.Services;

namespace NotesBackend.Mcp;

[McpServerResourceType]
public sealed class NoteMcpResources
{
    [McpServerResource(UriTemplate = "notes://{id}", Name = "Note", MimeType = "text/markdown")]
    [Description("Reads a note by ID as a markdown resource.")]
    public static async Task<TextResourceContents> ReadNote(
        INoteRepository notes,
        string id,
        CancellationToken cancellationToken)
    {
        var note = await notes.GetAsync(id, cancellationToken)
            ?? throw new InvalidOperationException($"Note not found: {id}");

        return new TextResourceContents
        {
            Uri = $"notes://{note.Id}",
            MimeType = "text/markdown",
            Text = $"# {note.Title}{Environment.NewLine}{Environment.NewLine}{note.Content}"
        };
    }
}
