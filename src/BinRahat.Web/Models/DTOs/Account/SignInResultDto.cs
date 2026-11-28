namespace BinRahat.Web.Models.DTOs.Account;

public class SignInResultDto
{
    public bool Succeeded { get; set; }
    public bool IsLockedOut { get; set; }
    public bool IsAdmin { get; set; }
    public string? Error { get; set; }
}
