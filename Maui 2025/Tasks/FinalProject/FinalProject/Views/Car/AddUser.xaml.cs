using FinalProject.ViewModels.Car;

namespace FinalProject.Views.Car;

/// <summary>
/// 
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.ContentPage" />
public partial class AddCar : ContentPage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddCar" /> class.
    /// </summary>
    /// <param name="vm">The vm.</param>
    public AddCar(AddCarViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}