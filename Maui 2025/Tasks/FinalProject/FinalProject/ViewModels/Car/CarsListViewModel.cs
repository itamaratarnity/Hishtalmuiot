namespace FinalProject.ViewModels.Car;

using FinalProject.Classes.Common;
using FinalProject.Classes.Helpers;
using FinalProject.Classes.Models;
using FinalProject.Classes.Models.Obsevables;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

/// <summary>
/// 
/// </summary>
/// <seealso cref="FinalProject.ViewModels.Common.ViewModelBase" />
public class CarsListViewModel : ViewModelBase
{
    #region Fields
    /// <summary>
    /// The _rentService
    /// </summary>
    readonly ICrud<Car> service;
    /// <summary>
    /// The search text
    /// </summary>
    string _searchText = string.Empty;

    //-- list of Car
    /// <summary>
    /// The cars
    /// </summary>
    List<Car> _Cars = new List<Car>();

    //-- observable collections and items
    /// <summary>
    /// The selected task
    /// </summary>
    ObservableCar? _selectedTask;
    /// <summary>
    /// All cars
    /// </summary>
    ObservableCollection<ObservableCar> _allCars = new ObservableCollection<ObservableCar>();
    /// <summary>
    /// The filtered cars
    /// </summary>
    ObservableCollection<ObservableCar> _filteredCars = new ObservableCollection<ObservableCar>();

    //-- public memeber for the collection view
    /// <summary>
    /// Gets or sets the cars.
    /// </summary>
    /// <value>
    /// The cars.
    /// </value>
    public ObservableCollection<ObservableCar> Cars { get; set; } = new ObservableCollection<ObservableCar>();

    //-- load task
    /// <summary>
    /// The load cars task
    /// </summary>
    Task? loadCarsTask = null;
    /// <summary>
    /// The selected car
    /// </summary>
    ObservableCar? _selectedCar;
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="CarsListViewModel"/> class.
    /// </summary>
    /// <param name="service">The _rentService.</param>
    public CarsListViewModel(ICrud<Car> service) :
        base(Messages.CarsListTitle)
    {
        // inject _rentService from dependency injection
        this.service = service;

        // initialize commands
        LoadCarsCommand = new Command(async () => await OnLoadCarsCommand());
        FilterCarsCommand = new Command(async () => await OnFilterCarCommand());
        ClearFilterCommand = new Command(async () => await OnClearCommand());
        DeleteCarCommand = new Command<ObservableCar>(async (Car) => await OnDeleteCarCommand(Car));
        ShowCarDetailsCommand = new Command(async () => await OnShowCarDetailsCommand());


        //-- load Cars from _rentService
        loadCarsTask = OnLoadCarsCommand();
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

    //-- Filter and selected Car
    /// <summary>
    /// Gets or sets the search text.
    /// </summary>
    /// <value>
    /// The search text.
    /// </value>
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }
    }
    /// <summary>
    /// Gets or sets the selected car.
    /// </summary>
    /// <value>
    /// The selected car.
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
    /// Gets the load cars command.
    /// </summary>
    /// <value>
    /// The load cars command.
    /// </value>
    public ICommand LoadCarsCommand { get; }
    /// <summary>
    /// Gets the delete car command.
    /// </summary>
    /// <value>
    /// The delete car command.
    /// </value>
    public ICommand DeleteCarCommand { get; }
    /// <summary>
    /// Gets the show car details command.
    /// </summary>
    /// <value>
    /// The show car details command.
    /// </value>
    public ICommand ShowCarDetailsCommand { get; }
    /// <summary>
    /// Gets the clear filter command.
    /// </summary>
    /// <value>
    /// The clear filter command.
    /// </value>
    public ICommand ClearFilterCommand { get; }
    /// <summary>
    /// Gets the filter cars command.
    /// </summary>
    /// <value>
    /// The filter cars command.
    /// </value>
    public ICommand FilterCarsCommand { get; }

    #endregion

    #region Methods & Command Events

    /// <summary>
    /// Loads Car tasks from the _rentService.
    /// </summary>
    public async Task OnLoadCarsCommand()
    {
        IsBusy = true;
        try
        {
            Cars.Clear();
            _filteredCars.Clear();
            _allCars.Clear();
            await service.Init();
            _Cars = await service.All();
            foreach (var Car in _Cars)
            {
                _allCars.Add(new ObservableCar(Car));
            }
            foreach (var Car in _allCars)
            {
                if (Cars.Count(Cars => Cars.PlateNumber == Car.PlateNumber) == 0)
                    Cars.Add(Car);
            }
            IsBusy = false;
            HasError = false;
        }
        catch
        {
            await Application.Current!.Windows[0].Page!.DisplayAlert("תקלה בטעינת נתוני רכבים להשכרה", Messages.LoginError, "אישור");
            HasError = true;
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Called when [clear command].
    /// </summary>
    private async Task OnClearCommand()
    {
        IsBusy = true;
        Application.Current?.Dispatcher.Dispatch(() =>
        {
            Cars.Clear();
            foreach (var _Car in _Cars)
            {
                Cars.Add(new ObservableCar(_Car));
            }
        });
        IsBusy = false;
    }
    /// <summary>
    /// Called when [filter car command].
    /// </summary>
    private async Task OnFilterCarCommand()
    {
        IsBusy = true;
        await Task.Delay(500);
        if (!string.IsNullOrEmpty(SearchText))
        {
            _filteredCars = new ObservableCollection<ObservableCar>(_allCars.Where(u => u.PlateNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ||
                                                        u.Model.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ||
                                                        u.Year.ToString().Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ||
                                                        u.Price.ToString().Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                                                        ));
            Application.Current?.Dispatcher.Dispatch(() =>
            {
                Cars.Clear();
                foreach (var _Car in _filteredCars)
                {
                    if (Cars.Count(u=>u.PlateNumber == _Car.PlateNumber) == 0)
                        Cars.Add(_Car);
                }
            });

        }
        IsBusy = false;
    }
    /// <summary>
    /// Called when [delete car command].
    /// </summary>
    /// <param name="Car">The car.</param>
    private async Task OnDeleteCarCommand(ObservableCar Car)
    {
        if (Car == null) return;
        await this.service.Remove(Car.ToCar());
        Cars.Remove(Car);
    }
    /// <summary>
    /// Called when [show car details command].
    /// </summary>
    private async Task OnShowCarDetailsCommand()
    {
        if (SelectedCar == null)
            return;

        Dictionary<string, object> param = new Dictionary<string, object>();
        param.Add("Car", SelectedCar!.ToCar());
        await Shell.Current.GoToAsync("//CarsList/CarDetails", param);
    }

    #endregion
}