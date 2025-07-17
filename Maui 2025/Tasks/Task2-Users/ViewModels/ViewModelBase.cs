using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Task2.ViewModels
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        #region Events
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
        #region Fields
        private bool _isBusy = false;
        private bool _hasError = false;
        private string _errorText = string.Empty;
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
        #endregion
    }
}