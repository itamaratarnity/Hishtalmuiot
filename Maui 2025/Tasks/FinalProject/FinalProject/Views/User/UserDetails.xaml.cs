using FinalProject.ViewModels.User;

namespace FinalProject.Views.User;

public partial class UserDetails : ContentPage
{
    public UserDetails(UserDetailsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}