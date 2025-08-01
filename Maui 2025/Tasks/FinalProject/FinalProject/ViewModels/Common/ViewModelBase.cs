namespace FinalProject.ViewModels.Common; 

using System.ComponentModel;
using System.Runtime.CompilerServices;

public class ViewModelBase: INotifyPropertyChanged
{
    #region Fields
    private bool _isBusy;
    #endregion

    #region Properties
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

    public ViewModelBase(string Title)
    {
        this.Title = Title;
    }

    public string Title { get; internal set; } = string.Empty;
    #endregion

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
