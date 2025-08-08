using FinalProject.ViewModels.User;

namespace FinalProject.Views.User;

/// <summary>
///   <br />
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.ContentPage" />
public partial class UserDetails : ContentPage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UserDetails"/> class.
    /// </summary>
    /// <param name="vm">The vm.</param>
    public UserDetails(UserDetailsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}