using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
using SQLite;

namespace FinalProject.Classes.Services.Common;

/// <summary>
/// 
/// </summary>
/// <seealso cref="FinalProject.Classes.Services.Common.IDataService" />
public class SQLiteService : IDataService
{
    #region DB Constants
    /// <summary>
    /// The database filename
    /// </summary>
    const string DatabaseFilename = "RentACar.db3";
    /// <summary>
    /// דגלים לפתיחת מסד הנתונים.
    /// </summary>
    public const SQLiteOpenFlags Flags = SQLiteOpenFlags.ReadWrite |
                                                  SQLiteOpenFlags.Create |
                                                  SQLiteOpenFlags.SharedCache;
    #endregion

    #region DB Properties
    /// <summary>
    /// הנתיב לקובץ מסד הנתונים.
    /// </summary>
    /// <value>
    /// The database path.
    /// </value>
    string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);

    /// <summary>
    /// חיבור למסד הנתונים המקומי.
    /// </summary>
    SQLiteAsyncConnection? database;
    #endregion

    #region Constructor and INIT
    /// <summary>
    /// Initializes a new instance of the <see cref="SQLiteService" /> class.
    /// </summary>
    public SQLiteService()
    {
    }

    /// <summary>
    /// Initializes this instance.
    /// </summary>
    /// <returns></returns>
    public async Task<bool> Init()
    {
        if (database is not null)
            return false;

        try
        {
            database = new SQLiteAsyncConnection(DatabasePath, Flags);
            await database.CreateTableAsync<UserDto>();
            await database.CreateTableAsync<RentDto>();
            await database.CreateTableAsync<CarDto>();
            await LoadSampleDataAsync();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }
    }

    /// <summary>
    /// Loads the sample data asynchronous.
    /// </summary>
    public async Task LoadSampleDataAsync()
    {
        try
        {
            // Initialize the database if not already done
            await database!.DeleteAllAsync<UserDto>();
            await database!.DeleteAllAsync<CarDto>();
            await database!.DeleteAllAsync<RentDto>();

            // Load sample users
            List<UserDto> users = new List<UserDto>()
            {
                new UserDto()
                {
                    Address = "123 Main St",
                    BirthDate = new DateTime(1990, 1, 1),
                    Email ="admin@gmail.com",
                    Id = 1,
                    ImageBase64 = Classes.Common.Constants.AVATAR1,
                    IsAdmin = true,
                    Password = "admin123",
                    Phone = "1234567890",
                    UserId = "034737443",
                },
                new UserDto()
                {
                    Phone = "0987654321",
                    Address = "456 Elm St",
                    BirthDate = new DateTime(1992, 2, 2),
                    Password = "user123",
                    IsAdmin = false,
                    ImageBase64 = Classes.Common.Constants.AVATAR2,
                    Id = 2,
                    Email="user@gmail.com",
                    UserId = "028734764",
                }
            };

            // Insert sample users into the database
            if (await database.Table<UserDto>().CountAsync() == 0)
            {
                await database.InsertAllAsync(users);
            }

            // Load sample cars
            List<CarDto> cars = new List<CarDto>()
            {
                new CarDto() {
                    Id = 1,
                    PlateNumber = "90-234-22",
                    Model = "Corolla",
                    Year = 2020,
                    Price = 200,
                    ImageBase64 = Classes.Common.Constants.TOYOTA_COROLLA_URL
                },
                new CarDto() {
                    Id = 2,
                    PlateNumber = "90-234-23",
                    Model = "Tesla",
                    Year = 2021,
                    Price = 300,
                    ImageBase64 = Classes.Common.Constants.TESLA_MODEL_3_URL
                }
            };

            // Insert sample users into the database
            if (await database.Table<CarDto>().CountAsync() == 0)
            {
                await database.InsertAllAsync(cars);
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading sample data: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets the connection.
    /// </summary>
    /// <returns></returns>
    public SQLiteAsyncConnection? GetConnection()
    {
        return database;
    }

    #endregion


}