namespace FinalProject.Classes.Models;
public class Car
{
    public string PlateNumber { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public DateOnly FactoryDate { get; set; } = DateOnly.MinValue;
    public string ImageBase64 { get; set; } = string.Empty;
}