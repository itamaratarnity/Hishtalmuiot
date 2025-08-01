namespace FinalProject.Classes.Models;
public class User
{
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; } = DateOnly.MinValue;
    public string ImageBase64 { get; set; } = string.Empty;
    public bool IsAdmin { get; set; } = false;
}