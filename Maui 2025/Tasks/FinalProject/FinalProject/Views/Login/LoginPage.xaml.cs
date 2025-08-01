
using FinalProject.ViewModels.Login;

namespace FinalProject.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm ;
	}
}