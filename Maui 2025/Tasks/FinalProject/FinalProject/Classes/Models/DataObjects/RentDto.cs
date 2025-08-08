using SQLite;

namespace FinalProject.Classes.Models.DataObjects;

[Table("Rents")]
public class RentDto: Rent
{
    [PrimaryKey, AutoIncrement]
    public int Id
    {
        get; set;
    }

    #region Constructors
    /// <summary>Initializes a new instance of the <see cref="RentDto" /> class.</summary>
    /// <param name="rent">The rent.</param>
    public RentDto(Rent rent) : base()
    {
        if (rent == null)
            return;

        this.RentDate = rent.RentDate;
        this.ReturnDate = rent.ReturnDate;
        this.UserEmail = rent.UserEmail;
        this.PlateNumber = rent.PlateNumber;
    }

    public RentDto()
    {
    }
    #endregion
}