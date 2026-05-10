using System.Text.Json;
using NotesAppWeb.Models;

namespace NotesAppWeb.Services;

public class NoteService
{
    private readonly string filePath = "notes.json";

    public List<Note> GetNotes()
    {
        if (!File.Exists(filePath))
        {
            return new List<Note>();
        }

        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<Note>>(json) ?? new List<Note>();
    }

    public void AddNote(Note note)
    {
        List<Note> notes = GetNotes();
        notes.Add(note);
        SaveNotes(notes);
    }

    public void DeleteNote(int index)
    {
        List<Note> notes = GetNotes();

        if (index >= 0 && index < notes.Count)
        {
            notes.RemoveAt(index);
            SaveNotes(notes);
        }
    }

    private void SaveNotes(List<Note> notes)
    {
        string json = JsonSerializer.Serialize(
            notes,
            new JsonSerializerOptions { WriteIndented = true }
        );

        File.WriteAllText(filePath, json);
    }
}