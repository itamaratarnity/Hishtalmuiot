using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace FinalProject.Classes.Models.Obsevables
{
    public class ObservableRent : INotifyPropertyChanged
    {
        #region Fields
        Rent? rent;
        #endregion

        #region Constructors
        /// <summary>Initializes a new instance of the <see cref="ObservableRent" /> class.</summary>
        /// <param name="rent">The rent.</param>
        /// <exception cref="System.ArgumentNullException">rent - Rent cannot be null</exception>
        public ObservableRent(Rent rent)
        {
            this.rent = rent ?? throw new ArgumentNullException(nameof(rent), "Rent cannot be null");
        }
        #endregion

        #region Properties
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string CarId
        {
            get => rent!.PlateNumber;
            set
            {
                rent!.PlateNumber = value;
                OnPropertyChanged();
            }
        }

        public string UserId
        {
            get => rent!.UserEmail;
            set
            {
                rent!.UserEmail = value;
                OnPropertyChanged();
            }
        }

        public DateTime RentDate
        {
            get => rent!.RentDate;
            set
            {
                rent!.RentDate = value;
                OnPropertyChanged();
            }
        }

        public DateTime ReturnDate
        {
            get => rent!.ReturnDate;
            set
            {
                rent!.ReturnDate = value;
                OnPropertyChanged();
            }
        }

        public Rent? ToRent()
        {
            return rent;
        }
        #endregion
    }
}
