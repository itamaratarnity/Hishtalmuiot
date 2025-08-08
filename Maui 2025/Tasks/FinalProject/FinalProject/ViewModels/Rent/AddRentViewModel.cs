namespace FinalProject.ViewModels.Rent;

using FinalProject.Classes.Common;
using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;
using System.Windows.Input;

/// <summary>
/// 
/// </summary>
/// <seealso cref="FinalProject.ViewModels.Common.ViewModelBase" />
public class AddRentViewModel : ViewModelBase
{
    #region Fields
    /// <summary>
    /// The _rentService
    /// </summary>
    ICrud<Rent> _rentService;
    ICrud<Car> _carService;
    #endregion
    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="_rentService" /> class.
    /// </summary>
    /// <param name="service">The _rentService.</param>
    public AddRentViewModel(ICrud<Rent> service, ICrud<Car> carService) : base(Messages.AddRentMessage)
    {
        this._rentService = service;
        this._carService = carService;
        AddRentCommand = new Command(async () => await OnAddRent());
    }
    #endregion

    #region Properties
    private Rent Rent = new Rent();
    
    private string _carId = string.Empty;

    public string CarId
    {
        get => _carId;
        set { _carId = value; OnPropertyChanged(); }
    }

    #endregion

    #region Commands
    public ICommand AddRentCommand { get; }
    #endregion

    #region (Async) Methods/Events (delegates)
    private async Task<bool> OnAddRent()
    {
        if (string.IsNullOrWhiteSpace(CarId))
        {
            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (mainPage != null)
            {
                await mainPage.DisplayAlert("Validation", "Please enter all fields", "OK");
            }
            return false;
        }
        App app = (App)Application.Current!;
        string userId = app.CurrentUser?.UserId ?? string.Empty;

        // Check if the user is logged in
        List<Car> cars = await _carService.All();
        Car? car = cars.FirstOrDefault(c => c.PlateNumber == CarId);
        if (car == null)
        {
            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (mainPage != null)
            {
                await mainPage.DisplayAlert("Validation", "Car not found", "OK");
            }
            return false;
        }

        // Create a new Rent object
        this.Rent = new Rent()
        {
            CarId = car.PlateNumber,
            UserId = userId,
            RentDate = DateTime.Now,
            ReturnDate = DateTime.Now.AddDays(1) // Example: Rent for 1 day
        };

        await _rentService.Add(this.Rent);
        await Shell.Current.GoToAsync("//MyRents"); // Go back to previous page
        return true;
    }

    #endregion
}