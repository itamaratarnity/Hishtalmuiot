using FinalProject.Classes.Common;
using FinalProject.Classes.Models.Obsevables;
using FinalProject.Classes.Services.Common;
using FinalProject.ViewModels.Common;
using System.Windows.Input;

namespace FinalProject.ViewModels.User;
/// <summary>
///   <br />
/// </summary>
/// <seealso cref="FinalProject.ViewModels.Common.ViewModelBase" />
/// <seealso cref="Microsoft.Maui.Controls.IQueryAttributable" />
public class UserDetailsViewModel: ViewModelBase, IQueryAttributable
{
    #region Fields
    /// <summary>
    /// The service
    /// </summary>
    ICrud<Classes.Models.User> service;
    /// <summary>
    /// The user
    /// </summary>
    private ObservableUser _user = new ObservableUser(new Classes.Models.User());
    #endregion

    #region Properties
    /// <summary>
    /// Gets the user.
    /// </summary>
    /// <value>
    /// The user.
    /// </value>
    public ObservableUser User
    {
        get => _user!;
        private set
        {
            _user = value;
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
    /// Gets the save user command.
    /// </summary>
    /// <value>
    /// The save user command.
    /// </value>
    public ICommand SaveUserCommand
    {
        get;
    }
    #endregion
    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="UserDetailsViewModel"/> class.
    /// </summary>
    /// <param name="service">The service.</param>
    public UserDetailsViewModel(ICrud<Classes.Models.User> service) : 
        base(Messages.UserDetailsMessage)
    {
        this.service = service;
        this.SaveUserCommand = new Command(async () => await OnSaveUserCommand());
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
                                User.ImageBase64 = Convert.ToBase64String(bytes);
                                OnPropertyChanged(nameof(User)); // if binding directly and User isn't fully observable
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
                        User.ImageBase64 = Convert.ToBase64String(bytes);
                        OnPropertyChanged(nameof(User));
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
    /// Called when [save user command].
    /// </summary>
    private async Task OnSaveUserCommand()
    {
        if (User == null)
        {
            HasError = true;
            ErrorText = "User cannot be null";
            return;
        }
        IsBusy = true;
        try
        {
            await service.Update(User.ToUser());
            HasError = false;
            ErrorText = string.Empty;
            await Shell.Current.GoToAsync("//UsersList");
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
        FinalProject.Classes.Models.User user  = (FinalProject.Classes.Models.User)query["user"];
        this.User = new ObservableUser(user);
        OnPropertyChanged(nameof(User));
    }
    #endregion
}
