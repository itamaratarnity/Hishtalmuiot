using FinalProject.Classes.Models;
using SQLite;

namespace FinalProject.Classes.Services.Common
{
    public interface IDataService
    {
        public SQLiteAsyncConnection GetConnection();
        public Task<bool> Init();
    }
}
