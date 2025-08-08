namespace FinalProject.ViewModels.User;

using FinalProject.Classes.Common;
using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;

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
    IDataService service;
    #endregion
    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="AddUserViewModel" /> class.
    /// </summary>
    /// <param name="service">The service.</param>
    public AddUserViewModel(IDataService service) :base(Messages.AddUserMessage)
    {
        this.service = service;
    }
    #endregion
}