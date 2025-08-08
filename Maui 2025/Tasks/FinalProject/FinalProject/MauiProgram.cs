using Microsoft.Extensions.Logging;
using Task2.Helpers;

namespace FinalProject;

/// <summary>
///   <br />
/// </summary>
public static class MauiProgram
{
    /**
     * This method is the entry point of the application.
     * It sets up the MauiApp with the necessary configurations, services, and resources.
     * It uses Exension builder for services, view modal
     * @returns A configured MauiApp instance.
     */
    /// <summary>
    /// Creates the maui application.
    /// </summary>
    /// <returns></returns>
    public static MauiApp CreateMauiApp()
	{
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .AddPages()
            .AddViewModels()
            .AddServices()
            .AddFonts();

        builder.Logging.AddDebug();
        return builder.Build();
	}
}
