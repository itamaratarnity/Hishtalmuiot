using FinalProject.ViewModels.Login;
using FinalProject.ViewModels.User;

namespace FinalProject.Views.User;

public partial class UsersList : ContentPage
{
    public UsersList(UsersListViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}