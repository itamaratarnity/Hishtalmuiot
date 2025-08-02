using FinalProject.ViewModels.AppShell;
using FinalProject.Views.User;

namespace FinalProject.AppShells;

public partial class AppShellAdmin : Shell
{
    public AppShellAdmin(AppShellViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        Routing.RegisterRoute("//UsersList", typeof(UsersList));
        Routing.RegisterRoute("UsersList/UserDetails", typeof(UserDetails));
        Routing.RegisterRoute("UsersList/AddUser", typeof(AddUser));
        
    }
}