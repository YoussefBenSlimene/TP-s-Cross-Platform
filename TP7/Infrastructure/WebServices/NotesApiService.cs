using System.Diagnostics;
using System.Text;
using System.Text.Json;
using TP6.Models.Entities;
using TP6.Services;

namespace TP6.Infrastructure.WebServices;

/// <summary>
/// Implémentation du service de notes utilisant JSONPlaceholder API
/// </summary>
public class NotesApiService : INotesApiService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://jsonplaceholder.typicode.com";

    public NotesApiService()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri(BaseUrl);
    }

    /// <summary>
    /// Récupère toutes les notes depuis le serveur
    /// </summary>
    public async Task<List<Note>> GetNotesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/posts");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<List<Note>>(json, options) ?? new List<Note>();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur: {ex.Message}");
        }
        return new List<Note>();
    }

    /// <summary>
    /// Récupère une note spécifique par son ID
    /// </summary>
    public async Task<Note?> GetNoteAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/posts/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<Note>(json, options);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur: {ex.Message}");
        }
        return null;
    }

    /// <summary>
    /// Crée une nouvelle note sur le serveur
    /// </summary>
    public async Task<Note?> CreateNoteAsync(Note note)
    {
        try
        {
            var json = JsonSerializer.Serialize(note);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/posts", content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<Note>(responseJson, options);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur création: {ex.Message}");
        }
        return null;
    }

    /// <summary>
    /// Met à jour une note existante
    /// </summary>
    public async Task<Note?> UpdateNoteAsync(Note note)
    {
        try
        {
            var json = JsonSerializer.Serialize(note);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"/posts/{note.Id}", content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<Note>(responseJson, options);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur mise à jour: {ex.Message}");
        }
        return null;
    }

    /// <summary>
    /// Supprime une note par son ID
    /// </summary>
    public async Task<bool> DeleteNoteAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/posts/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur suppression: {ex.Message}");
        }
        return false;
    }
}
