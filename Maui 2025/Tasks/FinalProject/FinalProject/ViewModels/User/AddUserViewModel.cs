namespace FinalProject.ViewModels.User;

using FinalProject.Classes.Common;
using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;

public class AddUserViewModel : ViewModelBase
{
    #region Fields
    ICrud<User> service;
    #endregion
    #region Constructors
    public AddUserViewModel(ICrud<User> service) :base(Messages.AddUserMessage)
    {
        this.service = service;
    }
    #endregion
}