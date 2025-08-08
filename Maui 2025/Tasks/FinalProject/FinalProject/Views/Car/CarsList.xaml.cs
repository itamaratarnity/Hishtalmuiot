using FinalProject.ViewModels.Car;
using FinalProject.ViewModels.Login;
using FinalProject.ViewModels.User;

namespace FinalProject.Views.Car;

public partial class CarsList : ContentPage
{
    public CarsList(CarsListViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}