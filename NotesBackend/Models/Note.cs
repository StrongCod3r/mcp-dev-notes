namespace NotesBackend.Models;

public sealed record Note(
    string Id,
    string Title,
    string Content,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record CreateNoteRequest(string Title, string Content);

public sealed record NoteSummary(
    string Id,
    string Title,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record NoteSearchResult(
    string Id,
    string Title,
    string Preview,
    DateTimeOffset UpdatedAt);
