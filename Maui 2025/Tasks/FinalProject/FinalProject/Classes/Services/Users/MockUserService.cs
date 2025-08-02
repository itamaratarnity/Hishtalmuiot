using FinalProject.Classes.Models;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;
using System.Text.Json;

namespace FinalProject.Classes.Services.Users
{
    public class MockUserService : ICrud<User>
    {
        #region Constant
        public const string AVATAR1 = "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";
        public const string AVATAR2 = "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";

        #endregion
        #region Fields
        protected List<User> users;
        #endregion
        #region Properties
        #endregion
        #region Constructors
        public MockUserService()
        {
            users = [];
        }
        #endregion
        #region Methods

        public async Task<bool> Add(User obj)
        {
            await Task.Delay(1000);
            users.Add(obj);
            return true;
        }

        public async Task<List<User>> All()
        {
            try
            {
                await Task.Delay(1000);
                return users;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting All cars: {ex.Message}");
                return users;
            }
        }

        public async Task<List<User>> Filter(Predicate<User> filter)
        {
            try
            {
                await Task.Delay(1000);
                return users.FindAll(filter);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting Filter cars: {ex.Message}");
                return users;
            }
        }

        public async Task<User> Get(object userId)
        {
            try
            {
                await Task.Delay(1000);
                return users.First(u => u.UserId.Equals(userId));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting user: {ex.Message}");
                return new User();
            }
        }

        public async Task<bool> Init()
        {
            try
            {
                await Task.Delay(1000);
                InitializeUsersAsync();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error initializing user service: {ex.Message}");
                return false;

            }

            async Task InitializeUsersAsync()
            {
                string? userJson = await SecureStorage.Default.GetAsync("users");
                if (!string.IsNullOrEmpty(userJson))
                {
                    users = JsonSerializer.Deserialize<List<User>>(userJson) ?? new List<User>();
                }
                else
                {
                    users = new List<User>()
                        {
                            new ()
                            {
                                UserId = "1",
                                FullName = "John Doe",
                                Address = "123 Main St",
                                Email = "johndoe@gmail.com",
                                Password = "password123",
                                Phone = "123-456-7890",
                                BirthDate = new DateOnly(1990, 1, 1),
                                ImageBase64 = AVATAR1,
                                IsAdmin = true
                            },
                            new ()
                            {
                                UserId = "2",
                                FullName = "Jane Smith",
                                Address = "456 Oak Ave",
                                Email = "janesmith@gmail.com",
                                Password = "password456",
                                Phone = "234-567-8901",
                                BirthDate = new DateOnly(1992, 2, 2),
                                ImageBase64 = AVATAR1,
                                 IsAdmin = true
                            },
                            new ()
                            {
                                UserId = "3",
                                FullName = "Alice Johnson",
                                Address = "789 Pine Rd",
                                Email = "alicej@gmail.com",
                                Password = "alicepass",
                                Phone = "345-678-9012",
                                BirthDate = new DateOnly(1988, 3, 3),
                                ImageBase64 = AVATAR2
                            },
                            new ()
                            {
                                UserId = "4",
                                FullName = "Bob Williams",
                                Address = "321 Maple St",
                                Email = "bobwilliams@gmail.com",
                                Password = "bobpassword",
                                Phone = "456-789-0123",
                                BirthDate = new DateOnly(1985, 4, 4),
                                ImageBase64 = AVATAR1
                            },
                            new ()
                            {
                                UserId = "5",
                                FullName = "Carol Brown",
                                Address = "654 Cedar Ave",
                                Email = "carolbrown@gmail.com",
                                Password = "carolpass",
                                Phone = "567-890-1234",
                                BirthDate = new DateOnly(1995, 5, 5),
                                ImageBase64 = AVATAR2
                            },
                            new ()
                            {
                                UserId = "6",
                                FullName = "David Lee",
                                Address = "987 Spruce Blvd",
                                Email = "davidlee@gmail.com",
                                Password = "davidpass",
                                Phone = "678-901-2345",
                                BirthDate = new DateOnly(1991, 6, 6),
                                ImageBase64 = AVATAR1
                            },
                            new ()
                            {
                                UserId = "7",
                                FullName = "Emily Clark",
                                Address = "159 Birch Ln",
                                Email = "emilyclark@gmail.com",
                                Password = "emilypass",
                                Phone = "789-012-3456",
                                BirthDate = new DateOnly(1993, 7, 7),
                                ImageBase64 = AVATAR2
                            },
                            new ()
                            {
                                UserId = "8",
                                FullName = "Frank Harris",
                                Address = "753 Willow Dr",
                                Email = "frankharris@gmail.com",
                                Password = "frankpass",
                                Phone = "890-123-4567",
                                BirthDate = new DateOnly(1987, 8, 8),
                                ImageBase64 = AVATAR1
                            },
                            new ()
                            {
                                UserId = "9",
                                FullName = "Grace Martin",
                                Address = "852 Aspen Ct",
                                Email = "gracemartin@gmail.com",
                                Password = "gracepass",
                                Phone = "901-234-5678",
                                BirthDate = new DateOnly(1994, 9, 9),
                                ImageBase64 = AVATAR2
                            },
                            new ()
                            {
                                UserId = "10",
                                FullName = "Henry Young",
                                Address = "951 Elm St",
                                Email = "henryyoung@gmail.com",
                                Password = "henrypass",
                                Phone = "012-345-6789",
                                BirthDate = new DateOnly(1996, 10, 10),
                                ImageBase64 = AVATAR1
                            },
                            new ()
                            {
                                UserId = "10",
                                FullName = "Admin",
                                Address = "Asher 8,Netanta",
                                Email = "admin",
                                Password = "1234",
                                Phone = "972-452-7890",
                                BirthDate = new DateOnly(1971, 8, 5),
                                ImageBase64 = AVATAR1,
                                IsAdmin = true

                            },
                             new ()
                            {
                                UserId = "11",
                                FullName = "User",
                                Address = "Jitomir 9,Tel aviv",
                                Email = "user",
                                Password = "1234",
                                Phone = "891-452-7890",
                                BirthDate = new DateOnly(1971, 8, 5),
                                ImageBase64 = AVATAR1
                            },
                        };
                    await SaveToStorage();
                }
            }
        }

        public async Task<bool> Remove(User obj)
        {
            try
            {
                await Task.Delay(1000);
                users.Remove(obj);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error removing user: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> Update(User obj)
        {
            await Task.Delay(1000);
            User? existing = users.Find(u => u.UserId == obj.UserId);
            if (existing != null)
            {
                existing.FullName = obj.FullName;
                existing.Address = obj.Address;
                existing.Email = obj.Email;
                existing.Password = obj.Password;
                existing.Phone = obj.Phone;
                existing.BirthDate = obj.BirthDate;
                existing.ImageBase64 = obj.ImageBase64;
                existing.IsAdmin = obj.IsAdmin;
            }
            await SaveToStorage();
            return true;

        }

        private async Task SaveToStorage()
        {
            string userJson = JsonSerializer.Serialize(users);
            await SecureStorage.Default.SetAsync("users", userJson);
        }
        #endregion
    }
}