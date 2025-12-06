using System.Text.Json.Serialization;

namespace TP6.Models.Entities;


public class Note
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("userId")]
    public int UserId { get; set; } = 1;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("body")]
    public string Body { get; set; } = string.Empty;

    // Propriété locale pour la compatibilité avec l'UI existante
    [JsonIgnore]
    public string Content
    {
        get => Body;
        set => Body = value;
    }

    [JsonIgnore]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public Note() { }

    public Note(string title, string content)
    {
        Title = title;
        Body = content;
    }

    public override string ToString() => $"{Title}: {Body}";
}
