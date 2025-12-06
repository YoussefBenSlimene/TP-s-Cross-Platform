using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TP6.Services;

namespace TP6.ViewModels;

public partial class ProfileViewModel : ObservableObject
{
    private readonly IUserApiService _userApiService;

    public ProfileViewModel(IUserApiService userApiService)
    {
        _userApiService = userApiService;
    }

    [ObservableProperty] private string name = "Chargement...";
    [ObservableProperty] private string username = "";
    [ObservableProperty] private string email = "";
    [ObservableProperty] private string phone = "";
    [ObservableProperty] private string website = "";
    [ObservableProperty] private string company = "";
    [ObservableProperty] private string address = "";
    [ObservableProperty] private bool isLoading = false;
    [ObservableProperty] private int notesCount = 0;
    [ObservableProperty] private int memberDays = 0;
    [ObservableProperty] private bool notificationsEnabled = true;
    [ObservableProperty] private bool darkModeEnabled = false;

    [RelayCommand]
    private async Task LoadProfile()
    {
        try
        {
            IsLoading = true;
            
            var user = await _userApiService.GetUserAsync(1);
            
            if (user != null)
            {
                Name = user.Name;
                Username = $"@{user.Username}";
                Email = user.Email;
                Phone = user.Phone;
                Website = user.Website;
                Company = user.Company?.Name ?? "";
                Address = user.Address != null 
                    ? $"{user.Address.Street}, {user.Address.City}" 
                    : "";
                NotesCount = 5; // Sample value
                MemberDays = 30; // Sample value
            }
            else
            {
                Name = "Erreur de chargement";
            }
        }
        catch (Exception ex)
        {
            Name = $"Erreur: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task GoBack() => await Shell.Current.GoToAsync("//MainPage");

    [RelayCommand]
    private async Task RefreshProfile() => await LoadProfile();
}
