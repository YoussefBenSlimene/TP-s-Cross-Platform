using TP6.Models.Entities;

namespace TP6.Services;

/// <summary>
/// Interface pour le service de gestion des utilisateurs via API Web
/// </summary>
public interface IUserApiService
{
    /// <summary>
    /// Récupère les informations d'un utilisateur par son ID
    /// </summary>
    Task<User?> GetUserAsync(int userId = 1);
}
