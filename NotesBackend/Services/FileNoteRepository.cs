using System.Text.Json;
using NotesBackend.Models;

namespace NotesBackend.Services;

public sealed class FileNoteRepository(IWebHostEnvironment environment) : INoteRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string _filePath = Path.Combine(environment.ContentRootPath, "Data", "notes.json");

    public async Task<Note> CreateAsync(string title, string content, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var notes = await ReadNotesUnsafeAsync(cancellationToken);
            var now = DateTimeOffset.UtcNow;
            var note = new Note(
                Guid.NewGuid().ToString("n"),
                title.Trim(),
                content.Trim(),
                now,
                now);

            notes.Add(note);
            await WriteNotesUnsafeAsync(notes, cancellationToken);
            return note;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<IReadOnlyList<NoteSummary>> ListAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            return [.. (await ReadNotesUnsafeAsync(cancellationToken))
                .OrderByDescending(note => note.UpdatedAt)
                .Select(note => new NoteSummary(note.Id, note.Title, note.CreatedAt, note.UpdatedAt))];
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<IReadOnlyList<NoteSearchResult>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);

        var normalizedQuery = query.Trim();
        await _gate.WaitAsync(cancellationToken);
        try
        {
            return [.. (await ReadNotesUnsafeAsync(cancellationToken))
                .Where(note =>
                    note.Title.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase) ||
                    note.Content.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(note => note.UpdatedAt)
                .Select(note => new NoteSearchResult(
                    note.Id,
                    note.Title,
                    BuildPreview(note.Content, normalizedQuery),
                    note.UpdatedAt))];
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Note?> GetAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        await _gate.WaitAsync(cancellationToken);
        try
        {
            return (await ReadNotesUnsafeAsync(cancellationToken))
                .FirstOrDefault(note => string.Equals(note.Id, id.Trim(), StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var notes = await ReadNotesUnsafeAsync(cancellationToken);
            var removed = notes.RemoveAll(note => string.Equals(note.Id, id.Trim(), StringComparison.OrdinalIgnoreCase)) > 0;

            if (removed)
            {
                await WriteNotesUnsafeAsync(notes, cancellationToken);
            }

            return removed;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<Note>> ReadNotesUnsafeAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<Note>>(stream, JsonOptions, cancellationToken) ?? [];
    }

    private async Task WriteNotesUnsafeAsync(List<Note> notes, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, notes, JsonOptions, cancellationToken);
    }

    private static string BuildPreview(string content, string query)
    {
        var matchIndex = content.IndexOf(query, StringComparison.OrdinalIgnoreCase);
        var start = matchIndex < 0 ? 0 : Math.Max(0, matchIndex - 40);
        var length = Math.Min(content.Length - start, 160);
        var preview = content.Substring(start, length).ReplaceLineEndings(" ");

        return start > 0 ? $"...{preview}" : preview;
    }
}
