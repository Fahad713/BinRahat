namespace BinRahat.Web.Models.DTOs.Notification;

public class SmsMessageDto
{
    /// <summary>Pakistani mobile number in any common format (03XX..., +923XX..., 923XX...).</summary>
    public string PhoneNumber { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
