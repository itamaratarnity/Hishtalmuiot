namespace FinalProject.ViewModels.Common; 

using System.ComponentModel;
using System.Runtime.CompilerServices;

/// <summary>
/// 
/// </summary>
/// <seealso cref="System.ComponentModel.INotifyPropertyChanged" />
public class ViewModelBase: INotifyPropertyChanged
{
    #region Fields
    /// <summary>
    /// The is busy
    /// </summary>
    private bool _isBusy;
    /// <summary>
    /// The has error
    /// </summary>
    private bool _hasError = false;
    /// <summary>
    /// The error text
    /// </summary>
    private string _errorText = string.Empty;
    #endregion

    #region Properties
    /// <summary>
    /// Gets or sets a value indicating whether this instance is busy.
    /// </summary>
    /// <value>
    ///   <c>true</c> if this instance is busy; otherwise, <c>false</c>.
    /// </value>
    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (_isBusy != value)
            {
                _isBusy = value;
                OnPropertyChanged(); // מודיע ל-UI על השינוי
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether this instance has error.
    /// </summary>
    /// <value>
    ///   <c>true</c> if this instance has error; otherwise, <c>false</c>.
    /// </value>
    public bool HasError
    {
        get => _hasError;
        set
        {
            if (_hasError != value)
            {
                _hasError = value;
                OnPropertyChanged(); // מודיע ל-UI על השינוי
            }
        }
    }
    /// <summary>
    /// Gets or sets the error text.
    /// </summary>
    /// <value>
    /// The error text.
    /// </value>
    public string ErrorText
    {
        get => _errorText;
        set
        {
            if (_errorText != value)
            {
                _errorText = value;
                OnPropertyChanged(); // מודיע ל-UI על השינוי
            }
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ViewModelBase"/> class.
    /// </summary>
    /// <param name="Title">The title.</param>
    public ViewModelBase(string Title)
    {
        this.Title = Title;
    }

    /// <summary>
    /// Gets the title.
    /// </summary>
    /// <value>
    /// The title.
    /// </value>
    public string Title { get; internal set; } = string.Empty;
    #endregion

    /// <summary>
    /// Occurs when a property value changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;
    /// <summary>
    /// Called when [property changed].
    /// </summary>
    /// <param name="propertyName">Name of the property.</param>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
