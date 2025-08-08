using FinalProject.AppShells;
using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Cars;
using FinalProject.Classes.Services.Common;
using FinalProject.Classes.Services.Users;
using FinalProject.ViewModels.AppShell;
using FinalProject.ViewModels.Car;
using FinalProject.ViewModels.Login;
using FinalProject.ViewModels.User;
using FinalProject.Views;
using FinalProject.Views.Car;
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
        //- views/pages of user
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<AddUser>();
        builder.Services.AddTransient<UsersList>();
        builder.Services.AddTransient<UserDetails>();

        //-- views/pages of cars
        builder.Services.AddTransient<CarsList>();
        builder.Services.AddTransient<CarDetails>();
        builder.Services.AddTransient<AddCar>();

        //-- view/pages of app shell
        builder.Services.AddSingleton<AppShellUser>();
        builder.Services.AddSingleton<AppShellAdmin>();


        return builder;
    }
    /// <summary>Adds the view models.</summary>
    /// <param name="builder">The builder.</param>
    /// <returns>
    ///   <br />
    /// </returns>
    public static MauiAppBuilder AddViewModels(this MauiAppBuilder builder)
    {
        //-- user view models
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<UsersListViewModel>();
        builder.Services.AddTransient<AddUserViewModel>();
        builder.Services.AddTransient<UserDetailsViewModel>();

        //-- cars view model
        builder.Services.AddTransient<CarsListViewModel>();
        builder.Services.AddTransient<AddCarViewModel>();
        builder.Services.AddTransient<CarDetailsViewModel>();

        //-- app shell view model

        builder.Services.AddSingleton<AppShellViewModel>();

        return builder;
    }
    public static MauiAppBuilder AddServices(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<LoginService>();
        builder.Services.AddSingleton<ICrud<User>, UserDataService>();
        builder.Services.AddSingleton<ICrud<Car>, CarsDataService>();
        builder.Services.AddSingleton<IDataService, SQLiteService>();
        return builder;
    }
}
