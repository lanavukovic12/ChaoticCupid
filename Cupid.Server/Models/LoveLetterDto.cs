namespace Cupid.Server.Models;

public class LoveLetterDto
{
    public string FromUsername { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int Age { get; set; }
    public string? PhoneNumber { get; set; }
    public string Message { get; set; } = string.Empty;
}