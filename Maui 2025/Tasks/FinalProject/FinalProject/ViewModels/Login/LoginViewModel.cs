/// <summary>
/// 
/// </summary>
namespace FinalProject.ViewModels.Login;

using FinalProject.AppShells;
using FinalProject.Classes.Common;
using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using FinalProject.Classes.Services.Users;
using FinalProject.ViewModels.AppShell;
using FinalProject.ViewModels.Common;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Input;

/// <summary>
/// 
/// </summary>
/// <seealso cref="FinalProject.ViewModels.Common.ViewModelBase" />
public class LoginViewModel : ViewModelBase
{
    #region Fields
    /// <summary>
    /// The _rentService
    /// </summary>
    LoginService service;
    /// <summary>
    /// The provider
    /// </summary>
    IServiceProvider provider;
    /// <summary>
    /// The user name
    /// </summary>
    private string? _userName;
    /// <summary>
    /// The password
    /// </summary>
    private string? _password;
    /// <summary>
    /// The task
    /// </summary>
    private Task _task;
    #endregion

    #region Properties
    /// <summary>
    /// Gets or sets the name of the user.
    /// </summary>
    /// <value>
    /// The name of the user.
    /// </value>
    public string? UserName
    {
        get => _userName;
        set
        {
            if (_userName != value)
            {
                _userName = value;
                OnPropertyChanged(); // מודיע ל-UI על שינוי כדי לעדכן את התצוגה
                (LoginCommand as Command)?.ChangeCanExecute(); // בודק מחדש אם ניתן להפעיל את כפתור ההתחברות
            }
        }
    }
    /// <summary>
    /// Gets or sets the password.
    /// </summary>
    /// <value>
    /// The password.
    /// </value>
    public string? Password
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged(); // מודיע ל-UI על שינוי
                (LoginCommand as Command)?.ChangeCanExecute(); // בודק מחדש אם ניתן להפעיל את כפתור ההתחברות
            }
        }
    }
    #endregion

    #region Commands
    /// <summary>
    /// Gets the login command.
    /// </summary>
    /// <value>
    /// The login command.
    /// </value>
    public ICommand LoginCommand
    {
        get;
    }

    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="LoginViewModel"/> class.
    /// </summary>
    /// <param name="serviceProvider">The _rentService provider.</param>
    public LoginViewModel(IServiceProvider serviceProvider) :
        base(Messages.LoginTitle)
    {
        this.provider = serviceProvider;
        this.service = serviceProvider.GetRequiredService<LoginService>();
        LoginCommand = new Command(async () => await Login(), CanLogin);
        _task = LoadDataFromStorage();
    }
    #endregion

    #region Methods
    /// <summary>
    /// Loads the data from storage.
    /// </summary>
    public async Task LoadDataFromStorage()
    {
        UserName = await SecureStorage.Default.GetAsync("userName");
    }
    /// <summary>
    /// Determines whether this instance can login.
    /// </summary>
    /// <returns>
    ///   <c>true</c> if this instance can login; otherwise, <c>false</c>.
    /// </returns>
    public bool CanLogin()
    {
        return !string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(Password);
    }
    /// <summary>
    /// Logins this instance.
    /// </summary>
    private async Task Login()
    {
        try
        {
            IsBusy = true;
            bool found = await service.Login(UserName!, Password!);
            if (found)
            {
                await SecureStorage.Default.SetAsync("userName", UserName!);

                App app = (App)Application.Current!;
                
                User? user = await service.GetUser(UserName!);
                if (user ==null)
                {
                    await Application.Current!.Windows[0].Page!.DisplayAlert("סיסמא או שם משתמש לא נכונים", Messages.LoginError, "אישור");
                    IsBusy = false;
                    return;
                }
                app.CurrentUser = user;
                AppShellViewModel shellVm = provider.GetService<AppShellViewModel>()!;
                if (user!.IsAdmin == true)
                    Application.Current!.Windows[0].Page = new AppShellAdmin(shellVm);
                else
                    Application.Current!.Windows[0].Page = new AppShellUser(shellVm);
            }
            else
                await Application.Current!.Windows[0].Page!.DisplayAlert("חיבור כושל", Messages.LoginError, "אישור");
            IsBusy = false;
        }
        catch (Exception ex)
        {

            Console.WriteLine(ex.Message);
            IsBusy = false;
        }
   
    }
    #endregion
}