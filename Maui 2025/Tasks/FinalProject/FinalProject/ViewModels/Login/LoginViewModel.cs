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

public class LoginViewModel : ViewModelBase
{
    #region Fields
    LoginService service;
    IServiceProvider provider;
    private string? _userName;
    private string? _password;
    private Task _task;
    #endregion

    #region Properties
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
    public ICommand LoginCommand
    {
        get;
    }

    #endregion

    #region Constructors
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
    public async Task LoadDataFromStorage()
    {
        UserName = await SecureStorage.Default.GetAsync("userName");
    }
    public bool CanLogin()
    {
        return !string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(Password);
    }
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