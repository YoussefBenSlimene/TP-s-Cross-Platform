using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TP6.Models.Entities;
using TP6.Services;

namespace TP6.ViewModels;

public partial class CreateNoteViewModel : ObservableObject
{
    private readonly INotesApiService _notesApiService;

    public CreateNoteViewModel(INotesApiService notesApiService)
    {
        _notesApiService = notesApiService;
    }

    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty] private string content = string.Empty;
    [ObservableProperty] private bool isSaving = false;

    [RelayCommand]
    private async Task SaveNote()
    {
        try
        {
            IsSaving = true;
            
            var note = new Note 
            { 
                Title = Title, 
                Body = Content,
                UserId = 1
            };
            
            var createdNote = await _notesApiService.CreateNoteAsync(note);
            
            if (createdNote != null)
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Succès", 
                    $"Note créée avec ID: {createdNote.Id}", 
                    "OK");
                await Shell.Current.GoToAsync("//MainPage");
            }
            else
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Erreur", 
                    "Impossible de créer la note", 
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert(
                "Erreur", 
                ex.Message, 
                "OK");
        }
        finally
        {
            IsSaving = false;
        }
    }

    [RelayCommand]
    private async Task GoBack() => await Shell.Current.GoToAsync("//MainPage");
}
