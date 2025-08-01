using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;

namespace FinalProject.Classes.Services.Users
{
    public class FBUserService : ICrud<User>
    {
        public Task<bool> Add(User obj)
        {
            throw new NotImplementedException();
        }

        public Task<List<User>> All()
        {
            throw new NotImplementedException();
        }

        public Task<List<User>> Filter(Predicate<User> filter)
        {
            throw new NotImplementedException();
        }

        public Task<User> Get(object id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Init()
        {
            throw new NotImplementedException();
        }

        public Task<bool> Login(string user, string password)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Remove(User obj)
        {
            throw new NotImplementedException();
        }
    }
}
