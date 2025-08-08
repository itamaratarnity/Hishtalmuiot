using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;

namespace FinalProject.Classes.Services.Users
{
    /// <summary>
    ///   <br />
    /// </summary>
    /// <seealso cref="FinalProject.Classes.Services.Common.ICrud&lt;FinalProject.Classes.Models.User&gt;" />
    public class UserDataService : ICrud<User>
    {
        #region Fields
        /// <summary>
        /// The users
        /// </summary>
        protected List<User> users;
        /// <summary>
        /// The service
        /// </summary>
        IDataService service;
        #endregion
        #region Properties
        #endregion
        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="UserDataService"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public UserDataService(IDataService service)
        {
            users = [];
            this.service = service;
        }
        #endregion
        #region Methods

        /// <summary>
        /// Adds the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public async Task<bool> Add(User obj)
        {
            await Task.Delay(1000);
            UserDto userDto = new UserDto(obj);
            int rows = await this.service.GetConnection().InsertAsync(userDto);
            if (rows == 0)
            {
                return false;
            }

            users.Add(obj);
            return true;
        }

        /// <summary>
        /// Alls this instance.
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// Filters the specified filter.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Gets the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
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
                Debug.WriteLine($"Error initializing user service: {ex.Message}");
                return false;

            }
        }

        /// <summary>
        /// Removes the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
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

        /// <summary>
        /// Updates the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public async Task<bool> Update(User obj)
        {
            
            UserDto userDto = await this.service.GetConnection().Table<UserDto>().Where(u => u.UserId == obj.UserId).FirstOrDefaultAsync();
            if (userDto == null)
            {
                Debug.WriteLine($"User with ID {obj.UserId} not found.");
                return false;
            }

            userDto.FullName = obj.FullName;
            userDto.ImageBase64 = obj.ImageBase64;
            await this.service.GetConnection().UpdateAsync(userDto);
            users.Remove(obj);
            users.Add(obj);
            return true;

        }
        #endregion
    }
}