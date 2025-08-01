namespace FinalProject.ViewModels.User;

using FinalProject.Classes.Common;
using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;

public class UsersListViewModel : ViewModelBase
{
    #region Fields
    ICrud<User> service;
    #endregion
    #region Constructors
    public UsersListViewModel(ICrud<User> service): base(Messages.UserListTitle)
    {
        this.service = service;
    }
    #endregion
}