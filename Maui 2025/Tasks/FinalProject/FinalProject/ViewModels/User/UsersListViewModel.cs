/// <summary>
/// 
/// </summary>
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

/// <summary>
/// 
/// </summary>
/// <seealso cref="FinalProject.ViewModels.Common.ViewModelBase" />
public class UsersListViewModel : ViewModelBase
{
    #region Fields
    /// <summary>
    /// The service
    /// </summary>
    readonly ICrud<User> service;
    /// <summary>
    /// The search text
    /// </summary>
    string _searchText = string.Empty;

    //-- list of user
    /// <summary>
    /// The users
    /// </summary>
    List<User> _users = new List<User>();

    //-- observable collections and items
    /// <summary>
    /// The selected task
    /// </summary>
    ObservableUser? _selectedTask;
    /// <summary>
    /// All users
    /// </summary>
    ObservableCollection<ObservableUser> _allUsers = new ObservableCollection<ObservableUser>();
    /// <summary>
    /// The filtered users
    /// </summary>
    ObservableCollection<ObservableUser> _filteredUsers = new ObservableCollection<ObservableUser>();

    //-- public memeber for the collection view
    /// <summary>
    /// Gets or sets the users.
    /// </summary>
    /// <value>
    /// The users.
    /// </value>
    public ObservableCollection<ObservableUser> Users { get; set; } = new ObservableCollection<ObservableUser>();

    //-- load task
    /// <summary>
    /// The load users task
    /// </summary>
    Task? loadUsersTask = null;
    /// <summary>
    /// The selected user
    /// </summary>
    ObservableUser? _selectedUser;
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="UsersListViewModel"/> class.
    /// </summary>
    /// <param name="service">The service.</param>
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
    /// <summary>
    /// Gets the font search.
    /// </summary>
    /// <value>
    /// The font search.
    /// </value>
    public string FONT_SEARCH => FontHelper.Search;
    /// <summary>
    /// Gets the icon delete.
    /// </summary>
    /// <value>
    /// The icon delete.
    /// </value>
    public string ICON_DELETE => FontHelper.Delete;
    /// <summary>
    /// Gets the icon edit.
    /// </summary>
    /// <value>
    /// The icon edit.
    /// </value>
    public string ICON_EDIT => FontHelper.Edit;
    /// <summary>
    /// Gets the icon clear.
    /// </summary>
    /// <value>
    /// The icon clear.
    /// </value>
    public string ICON_CLEAR => FontHelper.Clear_all;
    /// <summary>
    /// Gets the icon load.
    /// </summary>
    /// <value>
    /// The icon load.
    /// </value>
    public string ICON_LOAD => FontHelper.Front_loader;
    /// <summary>
    /// Gets the icon refresh.
    /// </summary>
    /// <value>
    /// The icon refresh.
    /// </value>
    public string ICON_REFRESH => FontHelper.Refresh;

    //-- Filter and selected user
    /// <summary>
    /// Gets or sets the search text.
    /// </summary>
    /// <value>
    /// The search text.
    /// </value>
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
    /// <summary>
    /// Gets or sets the selected user.
    /// </summary>
    /// <value>
    /// The selected user.
    /// </value>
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
    /// <summary>
    /// Gets the load users command.
    /// </summary>
    /// <value>
    /// The load users command.
    /// </value>
    public ICommand LoadUsersCommand { get; }
    /// <summary>
    /// Gets the delete user command.
    /// </summary>
    /// <value>
    /// The delete user command.
    /// </value>
    public ICommand DeleteUserCommand { get; }
    /// <summary>
    /// Gets the add user command.
    /// </summary>
    /// <value>
    /// The add user command.
    /// </value>
    public ICommand AddUserCommand { get; }
    /// <summary>
    /// Gets the show user details command.
    /// </summary>
    /// <value>
    /// The show user details command.
    /// </value>
    public ICommand ShowUserDetailsCommand { get; }
    /// <summary>
    /// Gets the clear filter command.
    /// </summary>
    /// <value>
    /// The clear filter command.
    /// </value>
    public ICommand ClearFilterCommand { get; }
    /// <summary>
    /// Gets the filter users command.
    /// </summary>
    /// <value>
    /// The filter users command.
    /// </value>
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

    /// <summary>
    /// Called when [clear command].
    /// </summary>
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
    /// <summary>
    /// Called when [filter user command].
    /// </summary>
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
    /// <summary>
    /// Called when [delete user command].
    /// </summary>
    /// <param name="user">The user.</param>
    private async Task OnDeleteUserCommand(ObservableUser user)
    {
        if (user == null) return;
        await this.service.Remove(user.ToUser());
        Users.Remove(user);
    }
    /// <summary>
    /// Called when [show user details command].
    /// </summary>
    private async Task OnShowUserDetailsCommand()
    {
        if (SelectedUser == null)
            return;

        Dictionary<string, object> param = new Dictionary<string, object>();
        param.Add("user", SelectedUser!.ToUser());
        await Shell.Current.GoToAsync("//UsersList/UserDetails", param);
    }
    /// <summary>
    /// Called when [add user command].
    /// </summary>
    private async Task OnAddUserCommand()
    {
        await Shell.Current.GoToAsync("UsersList/AddUser");
    }
    #endregion
}