using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;

namespace FinalProject.Classes.Services.Cars
{
    public class CarsDataService : ICrud<Car>
    {
        #region Fields
        protected List<Car> Cars;
        IDataService service;
        #endregion
        #region Properties
        #endregion
        #region Constructors
        public CarsDataService(IDataService service)
        {
            Cars = [];
            this.service = service;
        }
        #endregion
        #region Methods

        public async Task<bool> Add(Car obj)
        {
            await Task.Delay(1000);
            CarDto CarDto = new CarDto(obj);
            await this.service.GetConnection().InsertAsync(obj);
            Cars.Add(obj);
            return true;
        }

        public async Task<List<Car>> All()
        {
            try
            {
                List<CarDto> CarDtos = await this.service.GetConnection().Table<CarDto>().ToListAsync();
                List<Car> Cars = CarDtos.Select(u => new Car(u)).ToList();
                return Cars;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting All cars: {ex.Message}");
                return Cars;
            }
        }

        public async Task<List<Car>> Filter(Predicate<Car> filter)
        {
            try
            {
                List<Car> Cars = await this.All();
                if (filter == null)
                    return Cars;

                return Cars.FindAll(filter);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting Filter cars: {ex.Message}");
                return Cars;
            }
        }

        public async Task<Car> Get(object CarId)
        {
            try
            {
                CarDto CarDto = await this.service.GetConnection().Table<CarDto>().Where(u => u.PlateNumber == (string)CarId).FirstOrDefaultAsync();
                if (CarDto == null)
                {
                    Debug.WriteLine($"Car with ID {CarId} not found.");
                    return new Car();
                }
                return new Car(CarDto);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting Car: {ex.Message}");
                return new Car();
            }
        }

        public async Task<bool> Init()
        {
            try
            {

                await this.service.Init();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error initializing Car service: {ex.Message}");
                return false;

            }
        }

        public async Task<bool> Remove(Car obj)
        {
            try
            {
                await this.service.GetConnection().DeleteAsync(obj);
                Cars.Remove(obj);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error removing Car: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> Update(Car obj)
        {
            
            CarDto CarDto = await this.service.GetConnection().Table<CarDto>().Where(u => u.PlateNumber == obj.PlateNumber).FirstOrDefaultAsync();
            if (CarDto == null)
            {
                Debug.WriteLine($"Car with ID {obj.PlateNumber} not found.");
                return false;
            }

            await this.service.GetConnection().DeleteAsync(CarDto);
            Cars.Remove(obj);
            return true;

        }
        #endregion
    }
}