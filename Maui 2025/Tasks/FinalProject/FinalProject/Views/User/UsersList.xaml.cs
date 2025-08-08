using FinalProject.ViewModels.Login;
using FinalProject.ViewModels.User;

namespace FinalProject.Views.User;

/// <summary>
/// 
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.ContentPage" />
public partial class UsersList : ContentPage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UsersList" /> class.
    /// </summary>
    /// <param name="vm">The vm.</param>
    public UsersList(UsersListViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}