namespace FinalProject.ViewModels.User;

using FinalProject.Classes.Common;
using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;
using System.Windows.Input;

/// <summary>
/// 
/// </summary>
/// <seealso cref="FinalProject.ViewModels.Common.ViewModelBase" />
public class AddUserViewModel : ViewModelBase
{
    #region Fields
    /// <summary>
    /// The service
    /// </summary>
    ICrud<User> service;
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="AddUserViewModel" /> class.
    /// </summary>
    /// <param name="service">The service.</param>
    public AddUserViewModel(ICrud<User> service) :base(Messages.AddUserMessage)
    {
        this.service = service;
        AddUserCommand = new Command(async () => await OnAddUser());
    }
    #endregion

    #region Properties
    private User user = new User();

    public string Name
    {
        get => user.FullName;
        set { user.FullName = value; OnPropertyChanged(); }
    }

    public string Email
    {
        get => user.Email;
        set { user.Email = value; OnPropertyChanged(); }
    }

    public string Phone
    {
        get => user.Phone;
        set { user.Phone = value; OnPropertyChanged(); }
    }

    public string Password
    {
        get => user.Password;
        set { user.Password = value; OnPropertyChanged(); }
    }
    #endregion

    #region Commands
    public ICommand AddUserCommand { get; }
    #endregion

    #region (Async) Methods/Events (delegates)
    private async Task<bool> OnAddUser()
    {
        if (string.IsNullOrWhiteSpace(Name) ||
            string.IsNullOrWhiteSpace(Phone) ||
            string.IsNullOrWhiteSpace(Email) ||
           string.IsNullOrWhiteSpace(Password))
        {
            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (mainPage != null)
            {
                await mainPage.DisplayAlert("Validation", "Please enter a", "OK");
            }
            return false;
        }
        user.ImageBase64 = (new Random().Next(2) == 0) ? Constants.AVATAR1 : Constants.AVATAR2;

        await service.Add(this.user);
        await Shell.Current.GoToAsync("//UsersList"); // Go back to previous page
        return true;
    }

    #endregion
}