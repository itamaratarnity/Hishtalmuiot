using FinalProject.ViewModels.Login;
using FinalProject.ViewModels.User;

namespace FinalProject.Views.User;

/// <summary>
/// 
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.ContentPage" />
public partial class AddUser : ContentPage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddUser" /> class.
    /// </summary>
    /// <param name="vm">The vm.</param>
    public AddUser(AddUserViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}