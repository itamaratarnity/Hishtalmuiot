using FinalProject.ViewModels.AppShell;
using FinalProject.Views.Car;
using FinalProject.Views.User;

namespace FinalProject.AppShells;

/// <summary>
/// 
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.Shell" />
public partial class AppShellAdmin : Shell
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppShellAdmin"/> class.
    /// </summary>
    /// <param name="vm">The vm.</param>
    public AppShellAdmin(AppShellViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        //-- register routes for user
        Routing.RegisterRoute("//UsersList", typeof(UsersList));
        Routing.RegisterRoute("UsersList/UserDetails", typeof(UserDetails));
        Routing.RegisterRoute("UsersList/AddUser", typeof(AddUser));

        //-- register routes for cars
        Routing.RegisterRoute("//CarsList", typeof(CarsList));
        Routing.RegisterRoute("CarsList/AddCar", typeof(CarsList));
    }
}