using Microsoft.Extensions.Logging;
using TP6.Infrastructure.WebServices;
using TP6.Models.Business;
using TP6.Services;
using TP6.ViewModels;
using TP6.Views;

namespace TP6;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddHttpClient();

		builder.Services.AddSingleton<INotesApiService, NotesApiService>();
		builder.Services.AddSingleton<IUserApiService, UserApiService>();
		builder.Services.AddSingleton<NoteService>();

		builder.Services.AddTransient<MainViewModel>();
		builder.Services.AddTransient<CreateNoteViewModel>();
		builder.Services.AddTransient<ProfileViewModel>();

		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<CreateNotePage>();
		builder.Services.AddTransient<ProfilePage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
