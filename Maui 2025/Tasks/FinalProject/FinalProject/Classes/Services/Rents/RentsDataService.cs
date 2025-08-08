using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;
using System.Runtime.InteropServices.ObjectiveC;

namespace FinalProject.Classes.Services.Rents
{
    /// <summary>
    ///   <br />
    /// </summary>
    /// <seealso cref="FinalProject.Classes.Services.Common.ICrud&lt;FinalProject.Classes.Models.Rent&gt;" />
    public class RentsDataService : ICrud<Rent>
    {
        #region Fields
        /// <summary>
        /// The rents
        /// </summary>
        protected List<Rent> Rents;
        /// <summary>
        /// The service
        /// </summary>
        IDataService service;
        #endregion
        #region Properties
        #endregion
        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="RentsDataService"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public RentsDataService(IDataService service)
        {
            Rents = [];
            this.service = service;
        }
        #endregion
        #region Methods

        /// <summary>
        /// Adds the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public async Task<bool> Add(Rent obj)
        {
            await Task.Delay(1000);
            RentDto RentDto = new RentDto(obj);
            await this.service.GetConnection().InsertAsync(obj);
            Rents.Add(obj);
            return true;
        }

        /// <summary>
        /// Alls this instance.
        /// </summary>
        /// <returns></returns>
        public async Task<List<Rent>> All()
        {
            try
            {
                List<RentDto> RentDtos = await this.service.GetConnection().Table<RentDto>().ToListAsync();
                List<Rent> Rents = RentDtos.Select(u => new Rent(u)).ToList();
                return Rents;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting All cars: {ex.Message}");
                return Rents;
            }
        }

        /// <summary>
        /// Filters the specified filter.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns></returns>
        public async Task<List<Rent>> Filter(Predicate<Rent> filter)
        {
            try
            {
                List<Rent> Rents = await this.All();
                if (filter == null)
                    return Rents;

                return Rents.FindAll(filter);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting Filter cars: {ex.Message}");
                return Rents;
            }
        }

        /// <summary>
        /// Gets the specified rent identifier.
        /// </summary>
        /// <param name="RentId">The rent identifier.</param>
        /// <returns></returns>
        public async Task<Rent> Get(object RentId)
        {
            try
            {
                RentDto RentDto = await this.service.GetConnection().Table<RentDto>().Where(u => u.Id == (int)RentId).FirstOrDefaultAsync();
                if (RentDto == null)
                {
                    Debug.WriteLine($"Rent with ID {RentId} not found.");
                    return new Rent();
                }
                return new Rent(RentDto);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting Rent: {ex.Message}");
                return new Rent();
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
                Debug.WriteLine($"Error initializing Rent service: {ex.Message}");
                return false;

            }
        }

        /// <summary>
        /// Removes the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public async Task<bool> Remove(Rent obj)
        {
            try
            {
                await this.service.GetConnection().DeleteAsync(obj);
                Rents.Remove(obj);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error removing Rent: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Updates the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public async Task<bool> Update(Rent obj)
        {
            
            RentDto RentDto = await this.service.GetConnection().Table<RentDto>().Where(u => u.UserEmail == obj.UserEmail && u.PlateNumber == obj.PlateNumber).FirstOrDefaultAsync();
            if (RentDto == null)
            {
                Debug.WriteLine($"Rent with user {obj.UserEmail}, car: {obj.PlateNumber} not found.");
                return false;
            }

            RentDto.ReturnDate = obj.RentDate;
            RentDto.PlateNumber = obj.PlateNumber;
            RentDto.UserEmail = obj.UserEmail;

            await this.service.GetConnection().UpdateAsync(RentDto);
            Rents.Remove(obj);
            return true;

        }
        #endregion
    }
}