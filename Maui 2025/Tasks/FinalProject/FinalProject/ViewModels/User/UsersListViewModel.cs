namespace FinalProject.ViewModels.User;

using FinalProject.Classes.Common;
using FinalProject.Classes.Helpers;
using FinalProject.Classes.Models;
using FinalProject.Classes.Models.Obsevables;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

public class UsersListViewModel : ViewModelBase
{
    #region Fields
    readonly ICrud<User> service;
    string _searchText = string.Empty;

    //-- list of user
    List<User> _users = new List<User>();

    //-- observable collections and items
    ObservableUser? _selectedTask;
    ObservableCollection<ObservableUser> _allUsers = new ObservableCollection<ObservableUser>();
    ObservableCollection<ObservableUser> _filteredUsers = new ObservableCollection<ObservableUser>();

    //-- public memeber for the collection view
    public ObservableCollection<ObservableUser> Users { get; set; } = new ObservableCollection<ObservableUser>();

    //-- load task
    Task? loadUsersTask = null;
    ObservableUser? _selectedUser;
    #endregion

    #region Constructors
    public UsersListViewModel(ICrud<User> service) :
        base(Messages.UserListTitle)
    {
        // inject service from dependency injection
        this.service = service;

        // initialize commands
        LoadUsersCommand = new Command(async () => await OnLoadUsersCommand());
        FilterUsersCommand = new Command(async () => await OnFilterUserCommand());
        ClearFilterCommand = new Command(async () => await OnClearCommand());
        DeleteUserCommand = new Command<ObservableUser>(async (user) => await OnDeleteUserCommand(user));
        ShowUserDetailsCommand = new Command(async () => await OnShowUserDetailsCommand());
        AddUserCommand = new Command(async () => await OnAddUserCommand());

        //-- load users from service
        loadUsersTask = OnLoadUsersCommand();
    }

    #endregion

    #region Properties
    //-- Font Icons
    public string FONT_SEARCH => FontHelper.Search;
    public string ICON_DELETE => FontHelper.Delete;
    public string ICON_EDIT => FontHelper.Edit;
    public string ICON_CLEAR => FontHelper.Clear_all;
    public string ICON_LOAD => FontHelper.Front_loader;
    public string ICON_REFRESH => FontHelper.Refresh;

    //-- Filter and selected user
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
    public ObservableUser? SelectedUser
    {
        get => _selectedUser;
        set
        {
            if (_selectedUser != value)
            {
                _selectedUser = value;
                OnPropertyChanged();
            }
        }
    }
    #endregion

    #region Commands
    public ICommand LoadUsersCommand { get; }
    public ICommand DeleteUserCommand { get; }
    public ICommand AddUserCommand { get; }
    public ICommand ShowUserDetailsCommand { get; }
    public ICommand ClearFilterCommand { get; }
    public ICommand FilterUsersCommand { get; }

    #endregion

    #region Methods & Command Events

    /// <summary>
    /// Loads User tasks from the service.
    /// </summary>
    public async Task OnLoadUsersCommand()
    {
        IsBusy = true;
        try
        {
            Users.Clear();
            _filteredUsers.Clear();
            _allUsers.Clear();
            await service.Init();
            _users = await service.All();
            foreach (var user in _users)
            {
                _allUsers.Add(new ObservableUser(user));
            }
            foreach (var user in _allUsers)
            {
                if (Users.Count(Users => Users.Email == user.Email) == 0)
                    Users.Add(user);
            }
            IsBusy = false;
            HasError = false;
        }
        catch
        {
            await Application.Current!.Windows[0].Page!.DisplayAlert("תקלה בטעינת נתוני משתמשי מערכת", Messages.LoginError, "אישור");
            HasError = true;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task OnClearCommand()
    {
        IsBusy = true;
        Application.Current?.Dispatcher.Dispatch(() =>
        {
            Users.Clear();
            foreach (var _user in _users)
            {
                Users.Add(new ObservableUser(_user));
            }
        });
        IsBusy = false;
    }
    private async Task OnFilterUserCommand()
    {
        IsBusy = true;
        await Task.Delay(500);
        if (!string.IsNullOrEmpty(SearchText))
        {
            _filteredUsers = new ObservableCollection<ObservableUser>(_allUsers.Where(u => u.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ||
                                                        u.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ||
                                                        u.Phone.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ||
                                                        u.Address.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ));
            Application.Current?.Dispatcher.Dispatch(() =>
            {
                Users.Clear();
                foreach (var _user in _filteredUsers)
                {
                    if (Users.Count(u=>u.Email == _user.Email) == 0)
                        Users.Add(_user);
                }
            });

        }
        IsBusy = false;
    }
    private async Task OnDeleteUserCommand(ObservableUser user)
    {
        if (user == null) return;
        await this.service.Remove(user.ToUser());
        Users.Remove(user);
    }
    private async Task OnShowUserDetailsCommand()
    {
        if (SelectedUser == null)
            return;

        Dictionary<string, object> param = new Dictionary<string, object>();
        param.Add("user", SelectedUser!.ToUser());
        await Shell.Current.GoToAsync("//UsersList/UserDetails", param);
    }
    private async Task OnAddUserCommand()
    {
        await Shell.Current.GoToAsync("UsersList/AddUser");
    }
    #endregion
}