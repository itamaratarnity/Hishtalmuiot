using FinalProject.ViewModels.AppShell;
using FinalProject.Views.User;

namespace FinalProject.AppShells;

/// <summary>
/// 
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.Shell" />
public partial class AppShellUser : Shell
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppShellUser"/> class.
    /// </summary>
    /// <param name="vm">The vm.</param>
    public AppShellUser(AppShellViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        //-- register routes for user
        Routing.RegisterRoute("//MyRents", typeof(UsersList));
        Routing.RegisterRoute("MyRents/AddRent", typeof(AddUser));

    }
}