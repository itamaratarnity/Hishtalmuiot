using System.Windows.Input;
using Task2.Models;
using Task2.Services;

namespace Task2.ViewModels
{
    public class AddUserPageViewModel: ViewModelBase
    {

        #region Fields
        private readonly ICrud<User> userService;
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
        #endregion

        #region Commands
        public ICommand AddUserCommand { get; }
        #endregion

        #region Constructor
        public AddUserPageViewModel(ICrud<User> userService) : base()
        {
            // inject service from dependency injection
            this.userService = userService;

            // initialize commands
            AddUserCommand = new Command(async () => await OnAddUser());
        }
        #endregion

        #region (Async) Methods/Events (delegates)
        private async Task<bool> OnAddUser()
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Phone) ||
                string.IsNullOrWhiteSpace(Email))
            {
                var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
                if (mainPage != null)
                {
                    await mainPage.DisplayAlert("Validation", "Please enter a", "OK");
                }
                return false;
            }

            user.ImageBase64 = (new Random().Next(2) == 0) ? UserService.AVATAR1 : UserService.AVATAR2;
            
            await userService?.Add(this.user);
            await Shell.Current.GoToAsync("/UsersPage"); // Go back to previous page
            return true;
        }

        #endregion

    }
}
