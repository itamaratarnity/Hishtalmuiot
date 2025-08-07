using FinalProject.AppShells;
using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using FinalProject.Classes.Services.Users;
using FinalProject.ViewModels.AppShell;
using FinalProject.ViewModels.Login;
using FinalProject.ViewModels.User;
using FinalProject.Views;
using FinalProject.Views.User;

namespace Task2.Helpers;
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
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<AddUser>();
        builder.Services.AddTransient<UsersList>();
        builder.Services.AddTransient<UserDetails>();

        builder.Services.AddSingleton<AppShellUser>();
        builder.Services.AddSingleton<AppShellAdmin>();


        return builder;
    }
    public static MauiAppBuilder AddViewModels(this MauiAppBuilder builder)
    {
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<UsersListViewModel>();
        builder.Services.AddTransient<AddUserViewModel>();
        builder.Services.AddTransient<UserDetailsViewModel>();

        builder.Services.AddSingleton<AppShellViewModel>();

        return builder;
    }
    public static MauiAppBuilder AddServices(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<LoginService>();
        builder.Services.AddSingleton<ICrud<User>, UserDataService>();
        builder.Services.AddSingleton<IDataService, SQLiteService>();
        return builder;
    }
}
