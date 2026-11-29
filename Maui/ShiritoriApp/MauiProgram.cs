using Microsoft.Extensions.Logging;
using ShiritoriApp.ViewModels;
using ShiritoriApp.Views;

namespace ShiritoriApp;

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

		// The recipes for the container (dependency injection).
		// Singleton: one GameViewModel for the whole app, shared by all the pages.
		// Transient: a new page object every time a page is asked for
		builder.Services.AddSingleton<GameViewModel>();
		builder.Services.AddTransient<PlayPage>();
		builder.Services.AddTransient<StatsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
