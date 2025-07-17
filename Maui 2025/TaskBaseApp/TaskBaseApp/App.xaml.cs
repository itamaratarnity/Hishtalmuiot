using TaskBaseApp.Views;

namespace TaskBaseApp
{
    public partial class App : Application
    {
		IServiceProvider? provider;
		Page? firstPage;
        public App(IServiceProvider IServiceProvider)
		{
			InitializeComponent();
			this.provider = provider;
			this.firstPage = provider?.GetService<UserTasksPage>();
		}

		protected override Window CreateWindow(IActivationState? activationState)
		{
			//return new Window(new AppShell());
			return new Window(firstPage);
		}
	}
}