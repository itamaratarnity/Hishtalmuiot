using FinalProject.ViewModels.Login;
using FinalProject.ViewModels.User;

namespace FinalProject.Views.User;

public partial class AddUser : ContentPage
{
    public AddUser(AddUserViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}