using FinalProject.ViewModels.Car;
using FinalProject.ViewModels.User;

namespace FinalProject.Views.Car;

/// <summary>
///   <br />
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.ContentPage" />
public partial class CarDetails : ContentPage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CarDetails"/> class.
    /// </summary>
    /// <param name="vm">The vm.</param>
    public CarDetails(CarDetailsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}