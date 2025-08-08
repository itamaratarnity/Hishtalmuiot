namespace FinalProject.ViewModels.Rent;

using FinalProject.Classes.Common;
using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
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
    ICrud<User> _userService;
    #endregion
    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="_rentService" /> class.
    /// </summary>
    public AddRentViewModel(ICrud<Rent> rentService, ICrud<Car> carService, ICrud<User> userService) : base(Messages.AddRentMessage)
    {
        this._rentService = rentService;
        this._carService = carService;
        this._userService = userService;
        AddRentCommand = new Command(async () => await OnAddRent());
    }
    #endregion

    #region Properties
    private Rent Rent = new Rent();

    private string _plateNumber = string.Empty;

    public string PlateNumber
    {
        get => _plateNumber;
        set { _plateNumber = value; OnPropertyChanged(); }
    }

    #endregion

    #region Commands
    public ICommand AddRentCommand { get; }
    #endregion

    #region (Async) Methods/Events (delegates)
    private async Task<bool> OnAddRent()
    {
        if (string.IsNullOrWhiteSpace(PlateNumber))
        {
            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (mainPage != null)
            {
                await mainPage.DisplayAlert("Validation", "Please enter all fields", "OK");
            }
            return false;
        }
        App app = (App)Application.Current!;
        string email = app.CurrentUser?.Email ?? string.Empty;
        List<User> users = await _userService.All();
        User? user = users.FirstOrDefault(u => u.Email == email);
        if (user == null)
        {
            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (mainPage != null)
            {
                await mainPage.DisplayAlert("Validation", "User not found", "OK");
            }
            return false;
        }

        // Check if the user is logged in
        List<Car> cars = await _carService.All();
        Car? car = cars.FirstOrDefault(c => c.PlateNumber == PlateNumber);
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
            PlateNumber = car.PlateNumber,
            UserEmail = user.Email,
            RentDate = DateTime.Now,
            ReturnDate = DateTime.Now.AddDays(1) // Example: Rent for 1 day
        };

        // Convert Rent to RentDto
        RentDto rentDto = new RentDto(this.Rent);

        // Add the RentDto to the service
        await _rentService.Add(rentDto);
        await Shell.Current.GoToAsync("//MyRents"); // Go back to previous page
        return true;
    }

    #endregion
}