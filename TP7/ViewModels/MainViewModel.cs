using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TP6.Models.Entities;
using TP6.Services;
using TP6.Views;

namespace TP6.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly INotesApiService _notesApiService;

    public MainViewModel(INotesApiService notesApiService)
    {
        _notesApiService = notesApiService;
        Notes = new ObservableCollection<Note>();
    }

    public ObservableCollection<Note> Notes { get; }

    [ObservableProperty]
    private string message = "Bienvenue ! Synchronisez vos notes.";

    [ObservableProperty]
    private bool isSyncing = false;

    [RelayCommand]
    private async Task SyncNotes()
    {
        try
        {
            IsSyncing = true;
            Message = "Synchronisation en cours...";

            var apiNotes = await _notesApiService.GetNotesAsync();
            
            Notes.Clear();
            foreach (var note in apiNotes)
                Notes.Add(note);
            
            Message = $"Synchronisé : {Notes.Count} notes récupérées";
        }
        catch (Exception ex)
        {
            Message = $"Erreur: {ex.Message}";
        }
        finally
        {
            IsSyncing = false;
        }
    }

    [RelayCommand]
    private async Task GoToCreateNote()
    {
        try
        {
            await Shell.Current.GoToAsync(nameof(CreateNotePage));
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("Erreur Navigation", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task GoToProfile()
    {
        try
        {
            await Shell.Current.GoToAsync(nameof(ProfilePage));
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("Erreur Navigation", ex.Message, "OK");
        }
    }
}
