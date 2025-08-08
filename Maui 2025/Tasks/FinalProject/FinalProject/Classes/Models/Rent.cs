using FinalProject.Classes.Models.DataObjects;

namespace FinalProject.Classes.Models;
public class Rent
{
    #region Properties
    public string UserEmail { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public DateTime RentDate { get; set; } = DateTime.MinValue;
    public DateTime ReturnDate { get; set; } = DateTime.MinValue;
    #endregion

    #region Constructors

    /// <summary>Initializes a new instance of the <see cref="Rent" /> class.</summary>
    public Rent() { }
    public Rent(RentDto rentDto)
    {
        if (rentDto == null)
            return;

        this.UserEmail = rentDto.UserEmail;
        this.PlateNumber = rentDto.PlateNumber;
        this.RentDate = rentDto.RentDate;
        this.ReturnDate = rentDto.ReturnDate;
    }
    #endregion
}