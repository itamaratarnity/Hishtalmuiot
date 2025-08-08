namespace FinalProject.ViewModels.AppShell;

using FinalProject.Classes.Common;
using FinalProject.ViewModels.Common;
using FinalProject.Views;
using System.Windows.Input;

/// <summary>
///   <br />
/// </summary>
/// <seealso cref="FinalProject.ViewModels.Common.ViewModelBase" />
public class AppShellViewModel : ViewModelBase
{
    #region Fields
    /// <summary>
    /// The provider
    /// </summary>
    IServiceProvider provider;
    #endregion

    #region Commands
    /// <summary>
    /// Gets the logout command.
    /// </summary>
    /// <value>
    /// The logout command.
    /// </value>
    public ICommand LogoutCommand
    {
        get;
    }
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="AppShellViewModel"/> class.
    /// </summary>
    /// <param name="provider">The provider.</param>
    public AppShellViewModel(IServiceProvider provider): base(Messages.AdminShellTitle)
    {
        this.provider = provider;
        LogoutCommand = new Command(Logout);
    }
    #endregion

    #region Methods
    /// <summary>
    /// Gets a value indicating whether this instance is admin.
    /// </summary>
    /// <value>
    ///   <c>true</c> if this instance is admin; otherwise, <c>false</c>.
    /// </value>
    public bool IsAdmin
    {
        get => (Application.Current as App)?.CurrentUser?.IsAdmin ?? false;
    }
    /// <summary>
    /// Logouts this instance.
    /// </summary>
    private void Logout()
    {
        (Application.Current as App)!.CurrentUser = null;
        OnPropertyChanged(nameof(IsAdmin));
        Page loginPage = provider.GetService<LoginPage>()!;
        Application.Current.Windows[0].Page = loginPage;
    }
    #endregion
}
