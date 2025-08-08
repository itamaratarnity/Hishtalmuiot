using FinalProject.Classes.Common;
using FinalProject.Classes.Models.Obsevables;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;
using System.Windows.Input;

namespace FinalProject.ViewModels.Car;
/// <summary>
///   <br />
/// </summary>
/// <seealso cref="FinalProject.ViewModels.Common.ViewModelBase" />
/// <seealso cref="Microsoft.Maui.Controls.IQueryAttributable" />
public class CarDetailsViewModel: ViewModelBase, IQueryAttributable
{
    #region Fields
    /// <summary>
    /// The _rentService
    /// </summary>
    ICrud<Classes.Models.Car> service;
    /// <summary>
    /// The Car
    /// </summary>
    private ObservableCar _Car = new ObservableCar(new Classes.Models.Car());
    #endregion

    #region Properties
    /// <summary>
    /// Gets the Car.
    /// </summary>
    /// <value>
    /// The Car.
    /// </value>
    public ObservableCar Car
    {
        get => _Car!;
        private set
        {
            _Car = value;
            OnPropertyChanged(); // נודיע ל-UI שהמשימה התחלפה
        }
    }
    #endregion

    #region Commands
    /// <summary>
    /// Gets the select photo command.
    /// </summary>
    /// <value>
    /// The select photo command.
    /// </value>
    public ICommand SelectPhotoCommand
    {
        get;
    }

    /// <summary>
    /// Gets the save Car command.
    /// </summary>
    /// <value>
    /// The save Car command.
    /// </value>
    public ICommand SaveCarCommand
    {
        get;
    }
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="CarDetailsViewModel"/> class.
    /// </summary>
    /// <param name="service">The _rentService.</param>
    public CarDetailsViewModel(ICrud<Classes.Models.Car> service) : 
        base(Messages.CarDetailsMessage)
    {
        this.service = service;
        this.SaveCarCommand = new Command(async () => await OnSaveCarCommand());
        this.SelectPhotoCommand = new Command(async () => await OnSelectPhotoCommand());
    }
    #endregion

    #region Methods
    /// <summary>
    /// Called when [select photo command].
    /// </summary>
    private async Task OnSelectPhotoCommand()
    {
        try
        {
            string command = await Shell.Current.DisplayActionSheet("בחר פעולה", "אישור", "ביטול", "בחר תמונה קיימת", "צלם תמונה חדשה");
            FileResult photo;
            switch (command)
            {
                case "צלם תמונה חדשה":
                    if (MediaPicker.Default.IsCaptureSupported)
                    {
                        photo = await MediaPicker.Default.CapturePhotoAsync(new MediaPickerOptions() { Title = "בחר תמונה" });
                        if (photo != null)
                        {
                            // save the file into local storage
                            string localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);

                            using Stream sourceStream = await photo.OpenReadAsync();
                            using FileStream localFileStream = File.OpenWrite(localFilePath);
                            await sourceStream.CopyToAsync(localFileStream);
                            try
                            {
                                byte[] bytes = await File.ReadAllBytesAsync(localFilePath);
                                Car.ImageBase64 = Convert.ToBase64String(bytes);
                                OnPropertyChanged(nameof(Car)); // if binding directly and Car isn't fully observable
                            }
                            catch (Exception ex)
                            {
                                HasError = true;
                                ErrorText = $"Failed to encode image: {ex.Message}";
                            }
                        }
                    }
                    break;
                case "בחר תמונה קיימת":
                    photo = await MediaPicker.Default.PickPhotoAsync();
                    if (photo != null)
                    {
                        // save the file into local storage
                        byte[] bytes = await File.ReadAllBytesAsync(photo.FullPath);
                        Car.ImageBase64 = Convert.ToBase64String(bytes);
                        OnPropertyChanged(nameof(Car));
                    }
                    break;
                default:
                    break;
            }
        }
        catch (Exception ex)
        {
            await Application.Current!.Windows[0].Page!.DisplayAlert("שגיאה בפעולת מצלמה", ex.Message, "אישור");


        }
    }

    /// <summary>
    /// Called when [save Car command].
    /// </summary>
    private async Task OnSaveCarCommand()
    {
        if (Car == null)
        {
            HasError = true;
            ErrorText = "Car cannot be null";
            return;
        }
        IsBusy = true;
        try
        {
            await service.Update(Car.ToCar());
            HasError = false;
            ErrorText = string.Empty;
            await Shell.Current.GoToAsync("//CarsList");
        }
        catch (Exception ex)
        {
            HasError = true;
            ErrorText = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Applies the query attributes.
    /// </summary>
    /// <param name="query">The query.</param>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        FinalProject.Classes.Models.Car Car  = (FinalProject.Classes.Models.Car)query["Car"];
        this.Car = new ObservableCar(Car);
        OnPropertyChanged(nameof(Car));
    }
    #endregion
}
