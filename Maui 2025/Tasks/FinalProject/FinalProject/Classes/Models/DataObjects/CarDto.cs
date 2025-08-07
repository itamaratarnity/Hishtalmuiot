using SQLite;

namespace FinalProject.Classes.Models;

[Table("Cars")]
public class CarDto: Car 
{
    [PrimaryKey, AutoIncrement]
    public int Id
    {
        get; set;
    }

    #region Constructors
    public CarDto(Car car): base() {
        if (car == null)
            return;


        this.PlateNumber = car.PlateNumber;
        this.Model = car.Model;
        this.ImageBase64 = car.ImageBase64;
        this.Year = car.Year;
        this.Price = car.Price;
    }

    public CarDto()
    {
    }
    #endregion
}