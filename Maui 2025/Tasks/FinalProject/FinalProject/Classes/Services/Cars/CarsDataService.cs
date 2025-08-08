using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;

namespace FinalProject.Classes.Services.Cars
{
    /// <summary>
    ///   <br />
    /// </summary>
    /// <seealso cref="FinalProject.Classes.Services.Common.ICrud&lt;FinalProject.Classes.Models.Car&gt;" />
    public class CarsDataService : ICrud<Car>
    {
        #region Fields
        /// <summary>
        /// The cars
        /// </summary>
        protected List<Car> Cars;
        /// <summary>
        /// The _rentService
        /// </summary>
        IDataService service;
        #endregion
        #region Properties
        #endregion
        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="CarsDataService"/> class.
        /// </summary>
        /// <param name="service">The _rentService.</param>
        public CarsDataService(IDataService service)
        {
            Cars = [];
            this.service = service;
        }
        #endregion
        #region Methods

        /// <summary>
        /// Adds the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public async Task<bool> Add(Car obj)
        {
            await Task.Delay(1000);
            CarDto CarDto = new CarDto(obj);
            await this.service.GetConnection().InsertAsync(CarDto);
            Cars.Add(obj);
            return true;
        }

        /// <summary>
        /// Alls this instance.
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// Filters the specified filter.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Gets the specified car identifier.
        /// </summary>
        /// <param name="CarId">The car identifier.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        /// <returns></returns>
        public async Task<bool> Init()
        {
            try
            {

                await this.service.Init();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error initializing Car _rentService: {ex.Message}");
                return false;

            }
        }

        /// <summary>
        /// Removes the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Updates the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public async Task<bool> Update(Car obj)
        {
            
            CarDto CarDto = await this.service.GetConnection().Table<CarDto>().Where(u => u.PlateNumber == obj.PlateNumber).FirstOrDefaultAsync();
            if (CarDto == null)
            {
                Debug.WriteLine($"Car with ID {obj.PlateNumber} not found.");
                return false;
            }

            await this.service.GetConnection().UpdateAsync(CarDto);
            Cars.Remove(obj);
            Cars.Add(obj);
            return true;

        }
        #endregion
    }
}