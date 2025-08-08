using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace FinalProject.Classes.Models.Obsevables
{
    /// <summary>
    ///   <br />
    /// </summary>
    public class ObservableCar : INotifyPropertyChanged
    {
        #region Fields
        Car? car;
        #endregion

        #region Constructors
        public ObservableCar(Car car)
        {
            this.car = car ?? throw new ArgumentNullException(nameof(car), "Car cannot be null");
        }
        #endregion

        #region Properties
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public string PlateNumber
        {
            get => car!.PlateNumber;
            set
            {
                car!.PlateNumber = value;
                OnPropertyChanged();
            }
        }
        public string Model
        {
            get => car!.Model;
            set
            {
                car!.Model = value;
                OnPropertyChanged();
            }
        }

        public string ImageBase64
        {
            get => car!.ImageBase64;
            set
            {
                car!.ImageBase64 = value;
                OnPropertyChanged();
            }
        }

        public int Year
        {
            get => car!.Year;
            set
            {
                car!.Year = value;
                OnPropertyChanged();
            }
        }

        public int Price
        {
            get => car!.Price;
            set
            {
                car!.Price = value;
                OnPropertyChanged();
            }
        }

        public Car? ToCar()
        {
            return car;
        }
        #endregion
    }
}
