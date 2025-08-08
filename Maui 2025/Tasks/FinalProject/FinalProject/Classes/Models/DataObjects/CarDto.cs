using SQLite;

namespace FinalProject.Classes.Models;

/// <summary>
///   <br />
/// </summary>
/// <seealso cref="FinalProject.Classes.Models.Car" />
[Table("Cars")]
public class CarDto: Car 
{
    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    /// <value>
    /// The identifier.
    /// </value>
    [PrimaryKey, AutoIncrement]
    public int Id
    {
        get; set;
    }

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="CarDto"/> class.
    /// </summary>
    /// <param name="car">The car.</param>
    public CarDto(Car car): base() {
        if (car == null)
            return;


        this.PlateNumber = car.PlateNumber;
        this.Model = car.Model;
        this.ImageBase64 = car.ImageBase64;
        this.Year = car.Year;
        this.Price = car.Price;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CarDto"/> class.
    /// </summary>
    public CarDto()
    {
    }
    #endregion
}