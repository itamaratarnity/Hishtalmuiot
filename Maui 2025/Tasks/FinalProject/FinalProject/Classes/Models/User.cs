using FinalProject.Classes.Models.DataObjects;

namespace FinalProject.Classes.Models;
public class User
{
    #region Properties
    /// <summary>Gets or sets the user identifier.</summary>
    /// <value>The user identifier.</value>
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; } = DateTime.MinValue;
    public string ImageBase64 { get; set; } = string.Empty;
    public bool IsAdmin { get; set; } = false;
    #endregion

    #region Constructors
    public User(UserDto userDto) {

        if (userDto == null)
            return;

        this.UserId = userDto.UserId;
        this.Email = userDto.Email;
        this.FullName = userDto.FullName;
        this.Password = userDto.Password;
        this.Phone = userDto.Phone;
        this.Address = userDto.Address;
        this.BirthDate = userDto.BirthDate;
        this.ImageBase64 = userDto.ImageBase64;
        this.IsAdmin = userDto.IsAdmin;

    }

    public User() { }
    #endregion
}