using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using FinalProject.Views;

namespace FinalProject
{
    public partial class App : Application
    {
        #region Properties
        public User? CurrentUser { get; set; }
        Page? firstpage;
        SQLiteService? localDBService;
        Task loadSampleTask;
        #endregion

        #region Constructors 
        public App(IServiceProvider provider)
        {
            InitializeComponent();
            this.localDBService = provider.GetService<SQLiteService>();
            this.firstpage = provider.GetService<LoginPage>();
            this.loadSampleTask = LoadSampleDataAsync();
        }
        #endregion

        #region Methods
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(firstpage!);
        }

        private async Task LoadSampleDataAsync()
        {
            await localDBService!.Init().ConfigureAwait(false);
        }
        #endregion
    }
}