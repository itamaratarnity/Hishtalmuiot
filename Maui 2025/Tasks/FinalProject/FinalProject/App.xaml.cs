using FinalProject.Classes.Models;
using FinalProject.Views;

namespace FinalProject
{
    public partial class App : Application
    {
        #region Properties
        public User? CurrentUser { get; set; }
        Page? firstpage;
        #endregion

        #region Constructors 
        public App(IServiceProvider provider)
        {
            InitializeComponent();
            this.firstpage = provider.GetService<LoginPage>();
        }
        #endregion

        #region Methods
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(firstpage!);
        }
        #endregion
    }
}