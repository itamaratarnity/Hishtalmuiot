using FinalProject.ViewModels.User;

/// <summary>
/// 
/// </summary>
namespace FinalProject.ViewModels.Rent;

using FinalProject.Classes.Common;
using FinalProject.Classes.Helpers;
using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
using FinalProject.Classes.Models.Obsevables;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

/// <summary>
/// 
/// </summary>
/// <seealso cref="ViewModelBase" />
public class MyRentsViewModel : ViewModelBase
{
    #region Fields
    /// <summary>
    /// The _rentService
    /// </summary>
    readonly ICrud<Rent> rentsService;
    readonly ICrud<Car> carsService;
    readonly ICrud<User> usersService;
    readonly IFind<RentDto> findDtoService;

    //-- list of user cars
    /// <summary>
    /// The users
    /// </summary>
    List<Car> _cars = new List<Car>();

    //-- observable collections and items
    /// <summary>
    /// The selected task
    /// </summary>
    ObservableCar? _selectedTask;

    /// <summary>
    /// All free cars
    /// </summary>
    ObservableCollection<ObservableCar> _allCars = new ObservableCollection<ObservableCar>();


    //-- public memeber for the collection view
    /// <summary>
    /// Gets or sets the cars.
    /// </summary>
    /// <value>
    /// The users.
    /// </value>
    public ObservableCollection<ObservableCar> Cars { get; set; } = new ObservableCollection<ObservableCar>();

    //-- load task
    /// <summary>
    /// The load users task
    /// </summary>
    Task? loadUserCarsTask = null;
    /// <summary>
    /// The selected car
    /// </summary>
    ObservableCar? _selectedCar;
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="UsersListViewModel"/> class.
    /// </summary>
    /// <param name="rentsService">The _rentService.</param>
    /// <param name="carsService">The carsService.</param>
    public MyRentsViewModel(ICrud<Rent> rentsService, ICrud<Car> carsService, ICrud<User> userService, IFind<RentDto> findDtoService) :
        base(Messages.MyCarsTitle)
    {
        // inject _rentService from dependency injection
        this.rentsService = rentsService;
        this.carsService = carsService;
        this.usersService = userService;
        this.findDtoService = findDtoService;

        // initialize commands
        LoadRents = new Command(async () => await OnLoadRents());
        DeleteRent = new Command<ObservableCar>(async (user) => await OnDeleteUserCarsCommand(user));

        //-- load users from _rentService
        loadUserCarsTask = OnLoadRents();
    }

    #endregion

    #region Properties
    //-- Font Icons
    /// <summary>
    /// Gets the font search.
    /// </summary>
    /// <value>
    /// The font search.
    /// </value>
    public string FONT_SEARCH => FontHelper.Search;
    /// <summary>
    /// Gets the icon delete.
    /// </summary>
    /// <value>
    /// The icon delete.
    /// </value>
    public string ICON_DELETE => FontHelper.Delete;
    /// <summary>
    /// Gets the icon edit.
    /// </summary>
    /// <value>
    /// The icon edit.
    /// </value>
    public string ICON_EDIT => FontHelper.Edit;
    /// <summary>
    /// Gets the icon clear.
    /// </summary>
    /// <value>
    /// The icon clear.
    /// </value>
    public string ICON_CLEAR => FontHelper.Clear_all;
    /// <summary>
    /// Gets the icon load.
    /// </summary>
    /// <value>
    /// The icon load.
    /// </value>
    public string ICON_LOAD => FontHelper.Front_loader;
    /// <summary>
    /// Gets the icon refresh.
    /// </summary>
    /// <value>
    /// The icon refresh.
    /// </value>
    public string ICON_REFRESH => FontHelper.Refresh;


    /// <summary>
    /// Gets or sets the selected user.
    /// </summary>
    /// <value>
    /// The selected user.
    /// </value>
    public ObservableCar? SelectedCar
    {
        get => _selectedCar;
        set
        {
            if (_selectedCar != value)
            {
                _selectedCar = value;
                OnPropertyChanged();
            }
        }
    }
    #endregion

    #region Commands
    /// <summary>
    /// Gets the load users command.
    /// </summary>
    /// <value>
    /// The load users command.
    /// </value>
    public ICommand LoadRents { get; }
    /// <summary>
    /// Gets the delete user command.
    /// </summary>
    /// <value>
    /// The delete user command.
    /// </value>
    public ICommand DeleteRent { get; }

    /// <summary>
    /// Gets the delete user command.
    /// </summary>
    /// <value>
    /// The delete user command.
    /// </value>
    #endregion

    #region Methods & Command Events

    /// <summary>
    /// Loads User tasks from the _rentService.
    /// </summary>
    public async Task OnLoadRents()
    {
        IsBusy = true;
        try
        {
            Cars.Clear();
            await carsService.Init();
            await rentsService.Init();

            List<Rent> _allRents = await rentsService.All();
            List<Car> _allCars = await carsService.All();
            App app = (App)Application.Current!;

            string email = app.CurrentUser?.Email ?? string.Empty;
            List<User> _allUsers = await usersService.All();
            User? currentUser = _allUsers.FirstOrDefault(u => u.Email == email);
            if (currentUser == null)
            {
                await Application.Current!.Windows[0].Page!.DisplayAlert("שגיאה", "משתמש לא נמצא", "אישור");
                return;
            }

            List<Rent> _myRents = _allRents.FindAll(r => r.UserEmail == currentUser?.Email);
            List<Car> cars = new List<Car>();
            foreach (var car in _allCars)
            {
                if (_myRents.Count(r=>r.PlateNumber == car.PlateNumber) == 1)
                    cars.Add(car);
            }

            Cars.Clear();
            foreach (var car in cars)
                Cars.Add(new ObservableCar(car));

            IsBusy = false;
            HasError = false;
        }
        catch
        {
            await Application.Current!.Windows[0].Page!.DisplayAlert("תקלה בטעינת נתוני רכבים לשוכר", Messages.LoginError, "אישור");
            HasError = true;
        }
        finally
        {
            IsBusy = false;
        }
    }


    /// <summary>
    /// Called when [delete user command].
    /// </summary>
    /// <param name="car">The user.</param>
    private async Task OnDeleteUserCarsCommand(ObservableCar car)
    {
        IsBusy = true;
        try
        {
            if (car == null) return;
            App app = (App)Application.Current!;

            Rent rent = new Rent
            {
                PlateNumber = car.PlateNumber,
                UserEmail = app!.CurrentUser.Email
            };

            RentDto? rentDto = await findDtoService.Find(r=>r.UserEmail == rent.UserEmail && r.PlateNumber == rent.PlateNumber);
            if (rentDto == null)
            {
                await Application.Current!.Windows[0].Page!.DisplayAlert("שגיאה", "השכרה לא נמצאה", "אישור");
                return;
            }

            bool success = await rentsService.Remove(rentDto);
            if (success)
                Cars.Remove(car);

            IsBusy = false;
        }
        catch (Exception ex)
        {
            IsBusy = false;
            Console.WriteLine($"Error deleting user cae, {ex.Message}");
        }

    }

    #endregion
}