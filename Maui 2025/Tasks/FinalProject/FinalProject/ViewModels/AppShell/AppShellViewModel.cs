namespace FinalProject.ViewModels.AppShell;

using FinalProject.Classes.Common;
using FinalProject.ViewModels.Common;
using FinalProject.Views;
using System.Windows.Input;

public class AppShellViewModel : ViewModelBase
{
    #region Fields
    IServiceProvider provider;
    #endregion

    #region Commands
    public ICommand LogoutCommand
    {
        get;
    }
    #endregion

    #region Constructors
    public AppShellViewModel(IServiceProvider provider): base(Messages.AdminShellTitle)
    {
        this.provider = provider;
        LogoutCommand = new Command(Logout);
    }
    #endregion

    #region Methods
    public bool IsAdmin
    {
        get => (Application.Current as App)?.CurrentUser?.IsAdmin ?? false;
    }
    private void Logout()
    {
        (Application.Current as App)!.CurrentUser = null;
        OnPropertyChanged(nameof(IsAdmin));
        Page loginPage = provider.GetService<LoginPage>()!;
        Application.Current.Windows[0].Page = loginPage;
    }
    #endregion
}
