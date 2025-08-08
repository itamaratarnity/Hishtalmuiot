
using FinalProject.ViewModels.Login;

namespace FinalProject.Views;

/// <summary>
/// 
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.ContentPage" />
public partial class LoginPage : ContentPage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LoginPage"/> class.
    /// </summary>
    /// <param name="serviceProvider">The service provider.</param>
    public LoginPage(IServiceProvider serviceProvider)
	{
		InitializeComponent();
        BindingContext = serviceProvider.GetRequiredService<LoginViewModel>();
	}
}