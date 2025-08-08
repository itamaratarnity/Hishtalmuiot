namespace FinalProject.ViewModels.Car;

using FinalProject.Classes.Common;
using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;
using System.Windows.Input;

/// <summary>
/// 
/// </summary>
/// <seealso cref="FinalProject.ViewModels.Common.ViewModelBase" />
public class AddCarViewModel : ViewModelBase
{
    #region Fields
    /// <summary>
    /// The _rentService
    /// </summary>
    ICrud<Car> service;
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="AddCarViewModel" /> class.
    /// </summary>
    /// <param name="service">The _rentService.</param>
    public AddCarViewModel(ICrud<Car> service) :base(Messages.AddCarMessage)
    {
        this.service = service;
        AddCarCommand = new Command(async () => await OnAddCar());
    }
    #endregion

    #region Properties
    private Car Car = new Car();

    public string PlateNumber
    {
        get => Car.PlateNumber;
        set { Car.PlateNumber = value; OnPropertyChanged(); }
    }

    public string Model
    {
        get => Car.Model;
        set { Car.Model = value; OnPropertyChanged(); }
    }

    public int Year
    {
        get => Car.Year;
        set { Car.Year = value; OnPropertyChanged(); }
    }
    #endregion

    #region Commands
    public ICommand AddCarCommand { get; }
    #endregion

    #region (Async) Methods/Events (delegates)
    private async Task<bool> OnAddCar()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Model) ||
                string.IsNullOrWhiteSpace(PlateNumber) ||
                Year <= 0)
            {
                var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
                if (mainPage != null)
                {
                    await mainPage.DisplayAlert("Validation", "Please enter a", "OK");
                }
                return false;
            }
            Car.ImageBase64 = (new Random().Next(2) == 0) ? Constants.TOYOTA_COROLLA_URL : Constants.TESLA_MODEL_3_URL;

            CarDto carDto = new CarDto(this.Car);

            await service.Add(carDto);
            await Shell.Current.GoToAsync("//CarsList"); // Go back to previous page
            return true;

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }
    }

    #endregion
}