using NotesBackend.Models;

namespace NotesBackend.Services;

public interface INoteRepository
{
    Task<Note> CreateAsync(string title, string content, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NoteSummary>> ListAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NoteSearchResult>> SearchAsync(string query, CancellationToken cancellationToken = default);

    Task<Note?> GetAsync(string id, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
