using Task2.Models;
using Task2.Services;
using Task2.ViewModels;
using Task2.Views;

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
            builder.Services.AddTransient<AddUserPageViewModel, AddUserPageViewModel>();
            return builder;
        }
        public static MauiAppBuilder AddServices(this MauiAppBuilder builder)
        {
            builder.Services.AddScoped<ICrud<User>, UserService>();
            return builder;
        }
    }
}
