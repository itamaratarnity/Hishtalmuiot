using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;

namespace FinalProject.Classes.Services
{
    public class FireBaseDBUSerService : ICrud<Car>
    {
        public Task<bool> Add(Car obj)
        {
            throw new NotImplementedException();
        }

        public Task<List<Car>> All()
        {
            throw new NotImplementedException();
        }

        public Task<List<Car>> Filter(Predicate<Car> filter)
        {
            throw new NotImplementedException();
        }

        public Task<Car> Get(object id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Init()
        {
            throw new NotImplementedException();
        }

        public Task<bool> Remove(Car obj)
        {
            throw new NotImplementedException();
        }
    }
}
