using Microsoft.Extensions.DependencyInjection;
using TP6.ViewModels;

namespace TP6.Views;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		BindingContext = App.Services.GetRequiredService<MainViewModel>();
	}
}
