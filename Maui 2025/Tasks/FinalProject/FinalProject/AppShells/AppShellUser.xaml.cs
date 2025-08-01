using FinalProject.ViewModels.AppShell;
using FinalProject.Views.User;

namespace FinalProject.AppShells;

public partial class AppShellUser : Shell
{
    public AppShellUser(AppShellViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        Routing.RegisterRoute("//UsersList", typeof(UsersList));
    }
}