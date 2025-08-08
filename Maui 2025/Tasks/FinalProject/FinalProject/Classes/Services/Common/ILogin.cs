using FinalProject.Classes.Models;
namespace FinalProject.Classes.Services.Common;
/// <summary>
///   <br />
/// </summary>
public interface ILogin
{
    /// <summary>
    /// Logins the specified email.
    /// </summary>
    /// <param name="email">The email.</param>
    /// <param name="password">The password.</param>
    /// <returns></returns>
    public Task<bool> Login(string email, string password);

    /// <summary>
    /// Gets the user.
    /// </summary>
    /// <param name="user">The user.</param>
    /// <returns></returns>
    public Task<User?> GetUser(string user);
}