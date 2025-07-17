using Microsoft.Extensions.Logging;
using Task2.Helpers;

namespace Task2;

public static class MauiProgram
{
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
