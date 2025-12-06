using System.Diagnostics;
using System.Text.Json;
using TP6.Models.Entities;
using TP6.Services;

namespace TP6.Infrastructure.WebServices;

/// <summary>
/// Implémentation du service utilisateur utilisant JSONPlaceholder API
/// </summary>
public class UserApiService : IUserApiService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://jsonplaceholder.typicode.com";

    public UserApiService()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri(BaseUrl);
    }

    /// <summary>
    /// Récupère les informations d'un utilisateur par son ID
    /// </summary>
    public async Task<User?> GetUserAsync(int userId = 1)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/users/{userId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<User>(json, options);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur utilisateur: {ex.Message}");
        }
        return null;
    }
}
