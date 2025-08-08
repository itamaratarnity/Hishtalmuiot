using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace FinalProject.Classes.Models.Obsevables
{
    /// <summary>
    ///   <br />
    /// </summary>
    public class ObservableUser : INotifyPropertyChanged
    {
        #region Fields
        User? user;
        #endregion

        #region Constructors
        public ObservableUser(User user)
        {
            this.user = user ?? throw new ArgumentNullException(nameof(user), "User cannot be null");
        }
        #endregion

        #region Properties
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public string UserId
        {
            get => user!.UserId;
            set
            {
                user!.UserId = value;
                OnPropertyChanged();
            }
        }
        public string FullName
        {
            get => user!.FullName;
            set
            {
                user!.FullName = value;
                OnPropertyChanged();
            }
        }
        public string Email
        {
            get => user!.Email;
            set
            {
                user!.Email = value;
                OnPropertyChanged();
            }
        }
        public string Password
        {
            get => user!.Password;
            set
            {
                user!.Password = value;
                OnPropertyChanged();
            }
        }
        public string Phone
        {
            get => user!.Phone;
            set
            {
                user!.Phone = value;
                OnPropertyChanged();
            }
        }
        public string Address
        {
            get => user!.Address;
            set
            {
                user!.Address = value;
                OnPropertyChanged();
            }
        }
        public DateTime BirthDate
        {
            get => user!.BirthDate;
            set
            {
                user!.BirthDate = value;
                OnPropertyChanged();
            }
        }
        public string ImageBase64
        {
            get => user.ImageBase64;
            set
            {
                user.ImageBase64 = value;
                OnPropertyChanged();
            }
        }
        public bool IsAdmin
        {
            get => user.IsAdmin;
            set
            {
                user.IsAdmin = value;
                OnPropertyChanged();
            }
        }
        public User ToUser()
        {
            return user;
        }
        #endregion
    }
}
