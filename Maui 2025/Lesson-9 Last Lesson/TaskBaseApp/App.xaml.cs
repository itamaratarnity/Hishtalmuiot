using TaskBaseApp.Models;
using TaskBaseApp.Services;
using TaskBaseApp.Views;

namespace TaskBaseApp
{
    public partial class App : Application
    {
		public User? CurrentUser { get; set; }
		Page? firstpage;
		LocalDBService? localDBService;
		Task loadSampleTask;
        public App(IServiceProvider provider)
		{
			InitializeComponent();
			// Initialize the first page of the application
			this.firstpage =provider.GetService<LoginPage>();
			this.localDBService = provider.GetService<LocalDBService>();
			this.loadSampleTask = LoadSampleDataAsync();
        }

		private async Task LoadSampleDataAsync()
		{
			await localDBService!.Init().ConfigureAwait(false);
        }

		protected override Window CreateWindow(IActivationState? activationState)
		{
			//return new Window(new MyAppShell());
		// return new Window(new AppShell());
			return new Window(firstpage!);
		}
	}
}