namespace FinalProject.Classes.Models;
public class Car
{
    #region Properties
    public string PlateNumber { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string ImageBase64 { get; set; } = string.Empty;
    public int Year { get; set; } = 0;
    public int Price { get; set; } = 0;
    #endregion

    #region Constructors
    public Car()
    {
    }
    public Car(CarDto car)
    {
        if (car == null)
            return;

        this.PlateNumber = car.PlateNumber;
        this.Model = car.Model;
        this.ImageBase64 = car.ImageBase64;
        this.Year = car.Year;
        this.Price = car.Price;
    }
    #endregion
}