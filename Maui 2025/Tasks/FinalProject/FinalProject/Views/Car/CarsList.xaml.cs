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

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="CarsList" /> class.
    /// </summary>
    /// <param name="vm">The vm.</param>
    public CarsList(CarsListViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    #endregion

    #region Methods    
    /// <summary>
    /// reload on appearing
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        CarsListViewModel? vm = BindingContext as CarsListViewModel;
        if (vm != null)
        {
            vm.LoadCarsCommand.Execute(null);
        }
    }
    #endregion
}