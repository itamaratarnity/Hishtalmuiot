namespace Task2.Services
{
    public interface ICrud<T> where T : class
    {
        public Task<bool> Init();
        public Task<List<T>> All();
        public Task<List<T>> Filter(Predicate<T> filter);
        public Task<T> Get(object userId);
        public Task<bool> Add(T obj);
        public Task<bool> Remove(T obj);
    }
}