using System.Collections.ObjectModel;
using System.Windows.Input;
using Task2.Helper;
using Task2.Models;
using Task2.Services;

namespace Task2.ViewModels
{
    public class UsersPageViewModel : ViewModelBase
    {
        #region Fields


        private readonly ICrud<User> userService;
        string _searchText = string.Empty;
        List<User> _users = [];
        Task? task = null;
        #endregion
        #region Constructors
        public UsersPageViewModel(ICrud<User> userService) : base()
        {
            // inject service from dependency injection
            this.userService = userService;
            this.userService.Init().ContinueWith(t =>
            {
                if (t.IsFaulted)
                {
                    ErrorText = "Failed to initialize user service.";
                    HasError = true;
                }
                else
                {
                    // Load initial data
                    task = Task();
                }
            });

            // initialize commands
            AllUsersCommand = new Command(async () => await OnAllUsersCommand());
            DeleteUserCommand = new Command<User>(async (user) => await OnDeleteUserCommand(user));
            AddUserCommand = new Command<User>(async (user) => await OnAddUserCommand(user));
            GetUserCommand = new Command<User>(async (user) => await OnGetUserCommand(user));
            SearchUsersCommand = new Command(async () => await OnSearchUsersCommand());
            ReloadCommand = new Command(async () => await OnReloadCommand());
            ClearFilterCommand = new Command(() => SearchText = string.Empty);
        }
        #endregion
        #region Properties

        public string FONT_SEARCH => FontHelper.Search;
        public string ICON_DELETE => FontHelper.Delete;
        public string ICON_EDIT => FontHelper.Edit;
        public string ICON_CLEAR => FontHelper.Clear_all;
        public string ICON_LOAD => FontHelper.Front_loader;
        public string ICON_REFRESH => FontHelper.Refresh;
        
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<User> Users { get; set; } = [];
        #endregion
        #region Commands
        public ICommand AllUsersCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand AddUserCommand { get; }
        public ICommand GetUserCommand { get; }
        public ICommand SearchUsersCommand { get; }
        public ICommand ClearFilterCommand { get; }
        public ICommand ReloadCommand { get; }

        #endregion
        #region Methods & Command Events

        private async Task OnReloadCommand()
        {
            await this.userService.Init();
            this._users = await this.userService.All();
            if (_users != null)
            {
                Users.Clear();
                foreach (var item in _users)
                    Users.Add(item);
            }
            else
            {
                ErrorText = "Failed to load users.";
                HasError = true;
            }
        }


        private async Task OnAllUsersCommand()
        {
            this._users = await this.userService.All();
            if (_users != null)
            {
                Users.Clear();
                foreach (var item in _users)
                    Users.Add(item);
            }
            else
            {
                ErrorText = "Failed to load users.";
                HasError = true;
            }
        }

        private async Task OnSearchUsersCommand()
        {
            this._users = await this.userService.All();
            if (_users != null)
            {
                Users.Clear();
                foreach (var item in _users)
                    Users.Add(item);
            }
            else
            {
                ErrorText = "Failed to load users.";
                HasError = true;
            }
        }

        private async Task OnDeleteUserCommand(User obj)
        {
            if (_users != null)
            {
                await this.userService.Remove(obj);
                Users.Remove(obj);

            }
            else
            {
                ErrorText = "Failed to load users.";
                HasError = true;
            }
        }

        private async Task OnGetUserCommand(User obj)
        {
            if (_users != null)
            {
                await this.userService.Get(obj.UserId);
            }
            else
            {
                ErrorText = "Failed to get user.";
                HasError = true;
            }
        }

        private async Task OnAddUserCommand(User obj)
        {
            if (_users != null)
            {
                await this.userService.Add(obj);
                Users.Add(obj);
            }
            else
            {
                ErrorText = "Failed to add user.";
                HasError = true;
            }
        }

        private async Task? Task()
        {
            IsBusy = true;
            try
            {
                _users = await userService.All();
                Users.Clear();
                foreach (var item in _users)
                    Users.Add(item);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Loading users");
                ErrorText = ex.Message;
                HasError = true;
            }
            finally
            {

            }
            IsBusy = false;
        }
        #endregion
    }
}



