using Microsoft.Extensions.DependencyInjection;
using TP6.ViewModels;

namespace TP6.Views;

public partial class ProfilePage : ContentPage
{
	private readonly ProfileViewModel _viewModel;

	public ProfilePage()
	{
		InitializeComponent();
		_viewModel = App.Services.GetRequiredService<ProfileViewModel>();
		BindingContext = _viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.LoadProfileCommand.ExecuteAsync(null);
	}
}