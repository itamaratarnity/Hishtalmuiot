using FinalProject.Classes.Models;
using SQLite;

/// <summary>
/// IDataService
/// </summary>
namespace FinalProject.Classes.Services.Common
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDataService
    {
        /// <summary>
        /// Gets the connection.
        /// </summary>
        /// <returns></returns>
        public SQLiteAsyncConnection GetConnection();
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        /// <returns></returns>
        public Task<bool> Init();
    }
}
