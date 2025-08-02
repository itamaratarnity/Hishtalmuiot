using FinalProject.Classes.Models;

namespace FinalProject.Classes.Services.Common;
public interface ICrud<T> where T : class
{
    public Task<bool> Init();
    public Task<List<T>> All();
    public Task<List<T>> Filter(Predicate<T> filter);
    public Task<T> Get(object id);
    public Task<bool> Add(T obj);
    public Task<bool> Remove(T obj);
    public Task<bool> Update(T obj);
}