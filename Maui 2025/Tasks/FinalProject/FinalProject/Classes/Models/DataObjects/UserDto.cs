using SQLite;

namespace FinalProject.Classes.Models.DataObjects;

/// <summary>
///   <br />
/// </summary>
[Table("Users")]
public class UserDto: User
{
    [PrimaryKey, AutoIncrement]
    public int Id
    {
        get; set;
    }

    #region Constructors
    public UserDto(User user) : base()
    {
        if (user == null)
            return;

        this.Address = user.Address;
        this.BirthDate = user.BirthDate;
        this.Email = user.Email;
        this.FullName = user.FullName;
        this.ImageBase64 = user.ImageBase64;
        this.IsAdmin = user.IsAdmin;
        this.Password = user.Password;
        this.Phone = user.Phone;
        this.UserId = user.UserId;

    }

    public UserDto()
    {
    }
    #endregion
}