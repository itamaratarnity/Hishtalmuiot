using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;

namespace FinalProject.Classes.Services.Users
{
    public class UserDataService : ICrud<User>
    {
        #region Fields
        protected List<User> users;
        IDataService service;
        #endregion
        #region Properties
        #endregion
        #region Constructors
        public UserDataService(IDataService service)
        {
            users = [];
            this.service = service;
        }
        #endregion
        #region Methods

        public async Task<bool> Add(User obj)
        {
            await Task.Delay(1000);
            UserDto userDto = new UserDto(obj);
            await this.service.GetConnection().InsertAsync(obj);
            users.Add(obj);
            return true;
        }

        public async Task<List<User>> All()
        {
            try
            {
                List<UserDto> userDtos = await this.service.GetConnection().Table<UserDto>().ToListAsync();
                List<User> users = userDtos.Select(u => new User(u)).ToList();
                return users;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting All cars: {ex.Message}");
                return users;
            }
        }

        public async Task<List<User>> Filter(Predicate<User> filter)
        {
            try
            {
                List<User> users = await this.All();
                if (filter == null)
                    return users;

                return users.FindAll(filter);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting Filter cars: {ex.Message}");
                return users;
            }
        }

        public async Task<User> Get(object userId)
        {
            try
            {
                UserDto userDto = await this.service.GetConnection().Table<UserDto>().Where(u => u.UserId == (string)userId).FirstOrDefaultAsync();
                if (userDto == null)
                {
                    Debug.WriteLine($"User with ID {userId} not found.");
                    return new User();
                }
                return new User(userDto);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting user: {ex.Message}");
                return new User();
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
                Debug.WriteLine($"Error initializing user service: {ex.Message}");
                return false;

            }
        }

        public async Task<bool> Remove(User obj)
        {
            try
            {
                UserDto @delete = await this.service.GetConnection().Table<UserDto>().FirstAsync(u => u.Email == obj.Email);
                await this.service.GetConnection().DeleteAsync(@delete);
                users.Remove(obj);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error removing user: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> Update(User obj)
        {
            
            UserDto userDto = await this.service.GetConnection().Table<UserDto>().Where(u => u.UserId == obj.UserId).FirstOrDefaultAsync();
            if (userDto == null)
            {
                Debug.WriteLine($"User with ID {obj.UserId} not found.");
                return false;
            }

            await this.service.GetConnection().DeleteAsync(userDto);
            users.Remove(obj);
            return true;

        }
        #endregion
    }
}