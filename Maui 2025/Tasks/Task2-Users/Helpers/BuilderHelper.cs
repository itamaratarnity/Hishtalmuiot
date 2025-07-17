using Task2.Models;
using Task2.Services;
using Task2.ViewModels;

namespace Task2.Helpers
{
    public static class BuilderHelperExtensions
    {
        public static MauiAppBuilder AddFonts(this MauiAppBuilder builder)
        {
            builder.ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("MaterialSymbolsOutlined.ttf", "MaterialSymbols");
            });
            return builder;
        }
        
        public static MauiAppBuilder AddPages(this MauiAppBuilder builder)
        {
            return builder;
        }

        public static MauiAppBuilder AddViewModels(this MauiAppBuilder builder)
        {
            builder.Services.AddTransient<UsersPageViewModel, UsersPageViewModel>();
            return builder;
        }

        public static MauiAppBuilder AddServices(this MauiAppBuilder builder)
        {
            builder.Services.AddSingleton<ICrud<User>, UserService>();
            return builder;
        }
    }
}
