using FinalProject.ViewModels.Car;
using FinalProject.ViewModels.Login;
using FinalProject.ViewModels.User;

namespace FinalProject.Views.Car;

/// <summary>
/// 
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.ContentPage" />
public partial class CarsList : ContentPage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CarsList" /> class.
    /// </summary>
    /// <param name="vm">The vm.</param>
    public CarsList(CarsListViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}