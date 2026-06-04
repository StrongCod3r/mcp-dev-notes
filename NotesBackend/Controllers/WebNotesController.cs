using Microsoft.AspNetCore.Mvc;
using NotesBackend.Models;
using NotesBackend.Services;

namespace NotesBackend.Controllers;

[Route("notes")]
public sealed class WebNotesController(INoteRepository notes) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var summaries = await notes.ListAsync(cancellationToken);
        var fullNotes = new List<Note>(summaries.Count);

        foreach (var summary in summaries)
        {
            var note = await notes.GetAsync(summary.Id, cancellationToken);
            if (note is not null)
            {
                fullNotes.Add(note);
            }
        }

        return View(fullNotes);
    }
}
