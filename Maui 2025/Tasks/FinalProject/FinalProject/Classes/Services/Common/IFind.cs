namespace FinalProject.Classes.Services.Common
{
    public interface IFind<T> where T : class
    {
        Task<T> Find(Predicate<T> predicate); 
    }
}
