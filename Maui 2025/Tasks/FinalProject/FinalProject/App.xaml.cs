using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using FinalProject.Views;

namespace FinalProject
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="Microsoft.Maui.Controls.Application" />
    public partial class App : Application
    {
        #region Properties
        /// <summary>
        /// Gets or sets the current user.
        /// </summary>
        /// <value>
        /// The current user.
        /// </value>
        public User CurrentUser { get; set; } = new User();
        /// <summary>
        /// The firstpage
        /// </summary>
        Page? firstpage;
        /// <summary>
        /// The local database _rentService
        /// </summary>
        SQLiteService? localDBService;
        /// <summary>
        /// The load sample task
        /// </summary>
        Task loadSampleTask;
        #endregion

        #region Constructors 
        /// <summary>
        /// Initializes a new instance of the <see cref="App"/> class.
        /// </summary>
        /// <param name="provider">The provider.</param>
        public App(IServiceProvider provider)
        {
            InitializeComponent();
            this.localDBService = provider.GetService<SQLiteService>();
            this.firstpage = provider.GetService<LoginPage>();
            this.loadSampleTask = LoadSampleDataAsync();
        }
        #endregion

        #region Methods
        /// <summary>
        /// Creates the window.
        /// </summary>
        /// <param name="activationState">State of the activation.</param>
        /// <returns></returns>
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(firstpage!);
        }

        /// <summary>
        /// Loads the sample data asynchronous.
        /// </summary>
        private async Task LoadSampleDataAsync()
        {
            await localDBService!.Init().ConfigureAwait(false);
        }
        #endregion
    }
}