
using FinalProject.ViewModels.Login;

namespace FinalProject.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage(IServiceProvider serviceProvider)
	{
		InitializeComponent();
        BindingContext = serviceProvider.GetRequiredService<LoginViewModel>();
	}
}