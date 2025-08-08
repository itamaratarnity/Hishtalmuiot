using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;

namespace FinalProject.Classes.Services.Users;

/// <summary>
/// 
/// </summary>
/// <seealso cref="FinalProject.Classes.Services.Common.ILogin" />
public class LoginService : ILogin
{
    /// <summary>
    /// The service
    /// </summary>
    private IDataService? service;
    /// <summary>
    /// Initializes a new instance of the <see cref="LoginService" /> class.
    /// </summary>
    /// <param name="serviceProvider">The service provider.</param>
    public LoginService(IServiceProvider serviceProvider)
    {

        this.service = serviceProvider.GetService<IDataService>();
    }

    /// <summary>
    /// Gets the user.
    /// </summary>
    /// <param name="email">The email.</param>
    /// <returns></returns>
    public async Task<User?> GetUser(string email)
    {
        await this.service!.Init();
        UserDto userDto = await this.service!.GetConnection().Table<UserDto>()
            .FirstOrDefaultAsync(u => u.Email == email);

        return new User(userDto);
    }

    /// <summary>
    /// Logins the specified email.
    /// </summary>
    /// <param name="email">The email.</param>
    /// <returns></returns>
    /// <exception cref="System.ArgumentException">Email cannot be null or empty - email</exception>
    public async Task<User?> Login(string email)
    {
        await this.service!.Init();
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("Email cannot be null or empty", nameof(email));
        }
        UserDto userDto = await this.service!.GetConnection().Table<UserDto>()
            .FirstOrDefaultAsync(u => u.Email == email);
        if (userDto == null)
        {
            Debug.WriteLine($"User with email {email} not found.");
            return null;
        }
        return new User(userDto);
    }

    /// <summary>
    /// Logins the specified email.
    /// </summary>
    /// <param name="email">The email.</param>
    /// <param name="password">The password.</param>
    /// <returns></returns>
    public async Task<bool> Login(string email, string password)
    {
        try
        {
            await this.service!.Init();
            int count = await this.service!.GetConnection().Table<UserDto>()
           .CountAsync(u => u.Email == email && u.Password == password);

            return count == 1;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in Login, {ex.Message}");
            return false;
            
        }

       
    }
}