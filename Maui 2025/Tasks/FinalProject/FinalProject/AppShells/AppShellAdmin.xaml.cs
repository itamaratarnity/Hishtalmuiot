using FinalProject.ViewModels.AppShell;
using FinalProject.Views.Car;
using FinalProject.Views.User;

namespace FinalProject.AppShells;

public partial class AppShellAdmin : Shell
{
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
    }
}