using TP6.Models.Entities;

namespace TP6.Services;

/// <summary>
/// Interface pour le service de gestion des notes via API Web
/// </summary>
public interface INotesApiService
{
    /// <summary>
    /// Récupère toutes les notes depuis le serveur
    /// </summary>
    Task<List<Note>> GetNotesAsync();

    /// <summary>
    /// Récupère une note spécifique par son ID
    /// </summary>
    Task<Note?> GetNoteAsync(int id);

    /// <summary>
    /// Crée une nouvelle note sur le serveur
    /// </summary>
    Task<Note?> CreateNoteAsync(Note note);

    /// <summary>
    /// Met à jour une note existante
    /// </summary>
    Task<Note?> UpdateNoteAsync(Note note);

    /// <summary>
    /// Supprime une note par son ID
    /// </summary>
    Task<bool> DeleteNoteAsync(int id);
}
