using FinalProject.ViewModels.Login;
using FinalProject.ViewModels.Rent;
using FinalProject.ViewModels.User;

namespace FinalProject.Views.Rent;

/// <summary>
/// 
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.ContentPage" />
public partial class AddRent : ContentPage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddRent" /> class.
    /// </summary>
    /// <param name="vm">The vm.</param>
    public AddRent(AddRentViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}