using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;

namespace FinalProject.Classes.Services.Users;

public class LoginService : ILogin
{
    private IDataService? service;
    public LoginService(IServiceProvider serviceProvider)
    {

        this.service = serviceProvider.GetService<IDataService>();
    }

    public async Task<User?> GetUser(string email)
    {
        await this.service!.Init();
        UserDto userDto = await this.service!.GetConnection().Table<UserDto>()
            .FirstOrDefaultAsync(u => u.Email == email);

        return new User(userDto);
    }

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