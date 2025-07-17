using System.Diagnostics;
using Task2.Helpers;
using Task2.Models;

namespace Task2.Services
{
    public class UserService : ICrud<User>
    {
        #region Fields
        protected List<User> users;
        #endregion
        #region Properties
        #endregion
        #region Constructors
        public UserService()
        {
            this.users = [];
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
                Debug.WriteLine($"Error getting All users: {ex.Message}");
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
                Debug.WriteLine($"Error getting Filter users: {ex.Message}");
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
                InitializeUsers();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error initializing user service: {ex.Message}");
                return false;

            }

            void InitializeUsers()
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
                                ImageBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAAFUlEQVQYV2NkYGD4z0AEYBxVSFQAAAwAAf8A/1wAAAAASUVORK5CYII="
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
                                ImageBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAAIUlEQVQYV2NkYGD4z0AEYgYGBgYGJgYGBgYGJgYGBgYAAAwAAf8A/1wAAAAASUVORK5CYII="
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
                                ImageBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAAJUlEQVQYV2NkYGD4z0AEYgYGBgYGJgYGBgYGJgYGBgYGBgYAAAwAAf8A/1wAAAAASUVORK5CYII="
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
                                ImageBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAAKUlEQVQYV2NkYGD4z0AEYgYGBgYGJgYGBgYGJgYGBgYGBgYGBgYAAAwAAf8A/1wAAAAASUVORK5CYII="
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
                                ImageBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAALElEQVQYV2NkYGD4z0AEYgYGBgYGJgYGBgYGJgYGBgYGBgYGBgYGBgYAAAwAAf8A/1wAAAAASUVORK5CYII="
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
                                ImageBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAAI0lEQVQYV2NkYGD4z0AEYgYGBgYGJgYGBgYGJgYGBgYAAAwAAf8A/1wAAAAASUVORK5CYII="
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
                                ImageBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAAJklEQVQYV2NkYGD4z0AEYgYGBgYGJgYGBgYGJgYGBgYGBgYGBgYAAAwAAf8A/1wAAAAASUVORK5CYII="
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
                                ImageBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAAKklEQVQYV2NkYGD4z0AEYgYGBgYGJgYGBgYGJgYGBgYGBgYGBgYGBgYAAAwAAf8A/1wAAAAASUVORK5CYII="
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
                                ImageBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAALElEQVQYV2NkYGD4z0AEYgYGBgYGJgYGBgYGJgYGBgYGBgYGBgYGBgYAAAwAAf8A/1wAAAAASUVORK5CYII="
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
                                ImageBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAAIUlEQVQYV2NkYGD4z0AEYgYGBgYGJgYGBgYGJgYGBgYAAAwAAf8A/1wAAAAASUVORK5CYII="
                            }
                        };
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
        #endregion
    }
}