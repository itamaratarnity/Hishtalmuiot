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

public class CarsListViewModel : ViewModelBase
{
    #region Fields
    readonly ICrud<Car> service;
    string _searchText = string.Empty;

    //-- list of Car
    List<Car> _Cars = new List<Car>();

    //-- observable collections and items
    ObservableCar? _selectedTask;
    ObservableCollection<ObservableCar> _allCars = new ObservableCollection<ObservableCar>();
    ObservableCollection<ObservableCar> _filteredCars = new ObservableCollection<ObservableCar>();

    //-- public memeber for the collection view
    public ObservableCollection<ObservableCar> Cars { get; set; } = new ObservableCollection<ObservableCar>();

    //-- load task
    Task? loadCarsTask = null;
    ObservableCar? _selectedCar;
    #endregion

    #region Constructors
    public CarsListViewModel(ICrud<Car> service) :
        base(Messages.CarsListTitle)
    {
        // inject service from dependency injection
        this.service = service;

        // initialize commands
        LoadCarsCommand = new Command(async () => await OnLoadCarsCommand());
        FilterCarsCommand = new Command(async () => await OnFilterCarCommand());
        ClearFilterCommand = new Command(async () => await OnClearCommand());
        DeleteCarCommand = new Command<ObservableCar>(async (Car) => await OnDeleteCarCommand(Car));
        ShowCarDetailsCommand = new Command(async () => await OnShowCarDetailsCommand());


        //-- load Cars from service
        loadCarsTask = OnLoadCarsCommand();
    }

    #endregion

    #region Properties
    //-- Font Icons
    public string FONT_SEARCH => FontHelper.Search;
    public string ICON_DELETE => FontHelper.Delete;
    public string ICON_EDIT => FontHelper.Edit;
    public string ICON_CLEAR => FontHelper.Clear_all;
    public string ICON_LOAD => FontHelper.Front_loader;
    public string ICON_REFRESH => FontHelper.Refresh;

    //-- Filter and selected Car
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
    public ICommand LoadCarsCommand { get; }
    public ICommand DeleteCarCommand { get; }
    public ICommand ShowCarDetailsCommand { get; }
    public ICommand ClearFilterCommand { get; }
    public ICommand FilterCarsCommand { get; }

    #endregion

    #region Methods & Command Events

    /// <summary>
    /// Loads Car tasks from the service.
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
    private async Task OnDeleteCarCommand(ObservableCar Car)
    {
        if (Car == null) return;
        await this.service.Remove(Car.ToCar());
        Cars.Remove(Car);
    }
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