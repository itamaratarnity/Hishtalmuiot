using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;

namespace FinalProject.Classes.Services.Users
{
    public class LoginUserService : ILogin
    {
        private readonly ICrud<User> _userService;
        public LoginUserService(ICrud<User> userService)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            _userService.Init();
        }

        public async Task<User?> GetUser(string email)
        {
            var users = await this._userService.All();
            return users.First(u => u.Email == email);
        }

        public async Task<User?> Login(string email)
        {
            var users = await this._userService.All();
            var user = users.FirstOrDefault(u => u.Email == email);
            return user;
        }

        public async Task<bool> Login(string email, string password)
        {
            var users = await this._userService.All();
            return users.Any(u => u.Email == email && u.Password == password);
        }
    }
}