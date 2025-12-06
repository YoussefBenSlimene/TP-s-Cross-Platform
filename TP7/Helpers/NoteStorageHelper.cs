using TP6.Models.Entities;
using System.Text.Json;

namespace TP6.Helpers;

public static class NoteStorageHelper
{
    private const string NotesKey = "notes";

    public static void SaveNotes(IEnumerable<Note> notes)
    {
        var json = JsonSerializer.Serialize(notes);
        Preferences.Default.Set(NotesKey, json);
    }

    public static List<Note> LoadNotes()
    {
        var json = Preferences.Default.Get(NotesKey, "[]");
        return JsonSerializer.Deserialize<List<Note>>(json) ?? new List<Note>();
    }
}
