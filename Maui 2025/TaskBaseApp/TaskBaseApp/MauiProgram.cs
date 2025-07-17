using Microsoft.Extensions.Logging;
using TaskBaseApp.Service;
using TaskBaseApp.Views;
using TaskBaseApp.ViewModels;

namespace TaskBaseApp
{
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
                    #region הוספת פונטים חדשים
                    fonts.AddFont("MaterialSymbolsOutlined.ttf", "MaterialSymbols");
                    #endregion
                });

            builder
                .AddPages()
                .AddViewModels()
                .AddServices();

            builder.Logging.AddDebug()
;
            return builder.Build();
        }

        // add extension

        public static MauiAppBuilder AddPages(this MauiAppBuilder builder)
        {
            builder.Services.AddSingleton<Views.LoginPage>();
            builder.Services.AddSingleton<Views.UserTasksPage>();
            builder.Services.AddSingleton<Views.AddTaskPage>();
            builder.Services.AddSingleton<Views.TaskDetailsPage>();
            return builder;
        }


        public static MauiAppBuilder AddViewModels(this MauiAppBuilder builder)
        {
            builder.Services.AddTransient<ViewModels.LoginPageViewModel>();
            builder.Services.AddTransient<ViewModels.UserTasksPageViewModel>();
            builder.Services.AddTransient<ViewModels.AddTaskPageViewModel>();
            builder.Services.AddTransient<ViewModels.TaskDetailsPageViewModel>();
            return builder;
        }

        public static MauiAppBuilder AddServices(this MauiAppBuilder builder)
        {
            builder.Services.AddSingleton<ITaskServices, DBMokup>();
            return builder;
        }

    }
}
