using FinalProject.Classes.Models.DataObjects;

namespace FinalProject.Classes.Models;
public class Rent
{
    #region Properties
    public string UserId { get; set; } = string.Empty;
    public string CarId { get; set; } = string.Empty;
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

        this.UserId = rentDto.UserId;
        this.CarId = rentDto.CarId;
        this.RentDate = rentDto.RentDate;
        this.ReturnDate = rentDto.ReturnDate;
    }
    #endregion
}