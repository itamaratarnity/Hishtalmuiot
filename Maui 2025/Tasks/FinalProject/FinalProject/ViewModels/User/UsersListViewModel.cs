namespace FinalProject.ViewModels.User;

using FinalProject.Classes.Common;
using FinalProject.Classes.Helpers;
using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

public class UsersListViewModel : ViewModelBase
{
    #region Fields
    private readonly ICrud<User> userService;
    string _searchText = string.Empty;
    List<User> _all = [];
    List<User> _users = [];
    Task? task = null;
    #endregion

    #region Constructors
    public UsersListViewModel(ICrud<User> userService) :
        base(Messages.UserListTitle)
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
        FilterUsersCommand = new Command<string>(async (query) => await OnFilterUserCommand());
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
    public ICommand FilterUsersCommand { get; }

    #endregion

    #region Methods & Command Events

    private async Task OnReloadCommand()
    {
        IsBusy = true;
        this._users = _all;
        if (!string.IsNullOrEmpty(SearchText))
        {
            _users = await this.userService.Filter(u => u.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ||
                                                        u.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ||
                                                        u.Phone.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ||
                                                        u.Address.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        );
        }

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

    private async Task OnFilterUserCommand()
    {
        IsBusy = true;

        if (!string.IsNullOrEmpty(SearchText))
        {
            _users = await this.userService.Filter(u => u.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) 
                                                        ||
                                                        u.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ||
                                                        u.Phone.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ||
                                                        u.Address.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        );

            Users.Clear();
            foreach (var item in _users)
            {
                Users.Add(item);
            }
        }
        IsBusy = false;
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
        await Shell.Current.GoToAsync("/AddUserPage");
    }

    private async Task? Task()
    {
        IsBusy = true;
        try
        {
            _all = await userService.All();
            Users.Clear();
            foreach (var item in _all)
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