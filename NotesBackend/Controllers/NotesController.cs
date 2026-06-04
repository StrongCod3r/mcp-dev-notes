using Microsoft.AspNetCore.Mvc;
using NotesBackend.Models;
using NotesBackend.Services;

namespace NotesBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class NotesController(INoteRepository notes) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<Note>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Note>> Create(CreateNoteRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest("Title and content are required.");
        }

        var note = await notes.CreateAsync(request.Title, request.Content, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = note.Id }, note);
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<NoteSummary>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<NoteSummary>>> List(CancellationToken cancellationToken)
    {
        return Ok(await notes.ListAsync(cancellationToken));
    }

    [HttpGet("search")]
    [ProducesResponseType<IReadOnlyList<NoteSearchResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<NoteSearchResult>>> Search(
        [FromQuery] string query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest("Query is required.");
        }

        return Ok(await notes.SearchAsync(query, cancellationToken));
    }

    [HttpGet("{id}")]
    [ProducesResponseType<Note>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Note>> Get(string id, CancellationToken cancellationToken)
    {
        var note = await notes.GetAsync(id, cancellationToken);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        return await notes.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}
