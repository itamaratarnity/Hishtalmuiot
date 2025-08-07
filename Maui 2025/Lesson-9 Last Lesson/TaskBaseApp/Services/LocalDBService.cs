using SQLite;

namespace TaskBaseApp.Services
{
    /// <summary>
    /// במצב רגיל נשתמש המחלקה תממש את ממשק ITASKSERVICES
    /// ואז כל מה שיישאר זה להחליף את המימוש ב DI CONTAINER ב MAUI PROGRAM
    /// 
    /// </summary>
    public class LocalDBService
    {
        #region  קבועים לבסיס נתונים
        // קבועים לניהול
        public const string DatebaseFileName = "FinalTodoSQLLite.db3";
        public const SQLite.SQLiteOpenFlags Flags =
            SQLite.SQLiteOpenFlags.ReadWrite |
            SQLite.SQLiteOpenFlags.Create |
            SQLite.SQLiteOpenFlags.SharedCache;

        #endregion

        #region מאפיינים של SQLite
        public string DataBasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatebaseFileName);

        SQLiteAsyncConnection database;

        #endregion

        private async Task Init()
        {
            if (database is not null)
                return;

            try
            {
                // יצירת חיבור למסד הנתונים
                database = new SQLiteAsyncConnection(DataBasePath, Flags);
                // יצירת הטבלאות במסד הנתונים
                await database.CreateTableAsync<Models.DTOS.UserTaskDTO>();
                await database.CreateTableAsync<Models.DTOS.TaskCommentDTO>();
                await database.CreateTableAsync<Models.UrgencyLevel>();

            }
            catch (Exception ex)
            {

            }

        }
    }
}
