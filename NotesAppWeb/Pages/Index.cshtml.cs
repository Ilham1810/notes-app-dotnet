using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NotesAppWeb.Models;
using NotesAppWeb.Services;

namespace NotesAppWeb.Pages;

public class IndexModel : PageModel
{
    private readonly NoteService _noteService;

    public IndexModel(NoteService noteService)
    {
        _noteService = noteService;
    }

    public List<Note> Notes { get; set; } = new();

    [BindProperty]
    public Note NewNote { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public void OnGet()
    {
        Notes = _noteService.GetNotes();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            Notes = Notes
                .Where(note =>
                    note.Title.Contains(Search, StringComparison.OrdinalIgnoreCase) ||
                    note.Content.Contains(Search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    public IActionResult OnPostAdd()
    {
        if (!string.IsNullOrWhiteSpace(NewNote.Title) &&
            !string.IsNullOrWhiteSpace(NewNote.Content))
        {
            _noteService.AddNote(NewNote);
        }

        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int index)
    {
        _noteService.DeleteNote(index);
        return RedirectToPage();
    }
}