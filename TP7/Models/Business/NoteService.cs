using TP6.Models.Entities;
using System.Collections.ObjectModel;

namespace TP6.Models.Business;

public class NoteService
{
    public ObservableCollection<Note> Notes { get; set; } = new();

    public void AddNote(Note note)
    {
        if (note == null) throw new ArgumentNullException(nameof(note));
        Notes.Add(note);
    }

    public void RemoveNote(Note note)
    {
        if (note == null) return;
        Notes.Remove(note);
    }

    public IEnumerable<Note> GetAllNotes() => Notes;
}
