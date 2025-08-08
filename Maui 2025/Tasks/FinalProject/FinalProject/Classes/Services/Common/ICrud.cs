using FinalProject.Classes.Models;

namespace FinalProject.Classes.Services.Common;
/// <summary>
///   <br />
/// </summary>
/// <typeparam name="T"></typeparam>
public interface ICrud<T> where T : class
{
    /// <summary>
    /// Initializes this instance.
    /// </summary>
    /// <returns></returns>
    public Task<bool> Init();
    /// <summary>
    /// Alls this instance.
    /// </summary>
    /// <returns></returns>
    public Task<List<T>> All();
    /// <summary>
    /// Filters the specified filter.
    /// </summary>
    /// <param name="filter">The filter.</param>
    /// <returns></returns>
    public Task<List<T>> Filter(Predicate<T> filter);
    /// <summary>
    /// Gets the specified identifier.
    /// </summary>
    /// <param name="id">The identifier.</param>
    /// <returns></returns>
    public Task<T> Get(object id);
    /// <summary>
    /// Adds the specified object.
    /// </summary>
    /// <param name="obj">The object.</param>
    /// <returns></returns>
    public Task<bool> Add(T obj);
    /// <summary>
    /// Removes the specified object.
    /// </summary>
    /// <param name="obj">The object.</param>
    /// <returns></returns>
    public Task<bool> Remove(T obj);
    /// <summary>
    /// Updates the specified object.
    /// </summary>
    /// <param name="obj">The object.</param>
    /// <returns></returns>
    public Task<bool> Update(T obj);
}