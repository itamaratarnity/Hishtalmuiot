using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;
using System.Runtime.InteropServices.ObjectiveC;

namespace FinalProject.Classes.Services.Rents
{
    public class RentsDataService : ICrud<Rent>
    {
        #region Fields
        protected List<Rent> Rents;
        IDataService service;
        #endregion
        #region Properties
        #endregion
        #region Constructors
        public RentsDataService(IDataService service)
        {
            Rents = [];
            this.service = service;
        }
        #endregion
        #region Methods

        public async Task<bool> Add(Rent obj)
        {
            await Task.Delay(1000);
            RentDto RentDto = new RentDto(obj);
            await this.service.GetConnection().InsertAsync(obj);
            Rents.Add(obj);
            return true;
        }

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

        public async Task<bool> Update(Rent obj)
        {
            
            RentDto RentDto = await this.service.GetConnection().Table<RentDto>().Where(u => u.UserId == obj.UserId && u.CarId == obj.CarId).FirstOrDefaultAsync();
            if (RentDto == null)
            {
                Debug.WriteLine($"Rent with user {obj.UserId}, car: {obj.CarId} not found.");
                return false;
            }

            await this.service.GetConnection().DeleteAsync(RentDto);
            Rents.Remove(obj);
            return true;

        }
        #endregion
    }
}