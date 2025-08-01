using FinalProject.Classes.Models;

namespace FinalProject.Classes.Services.Common
{
    public interface ILogin
    {
        public Task<bool> Login(string email, string password);

        public Task<User?> GetUser(string user);
    }
}