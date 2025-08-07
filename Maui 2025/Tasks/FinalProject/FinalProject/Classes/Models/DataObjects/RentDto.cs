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
    public RentDto(Rent rent) : base()
    {
        if (rent == null)
            return;

        this.RentDate = rent.RentDate;
        this.ReturnDate = rent.ReturnDate;
        this.UserId = rent.UserId;
        this.CarId = rent.CarId;
    }

    public RentDto()
    {
    }
    #endregion
}