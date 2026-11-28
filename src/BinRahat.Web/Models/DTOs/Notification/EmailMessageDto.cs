namespace BinRahat.Web.Models.DTOs.Notification;

public class EmailMessageDto
{
    public string To { get; set; } = string.Empty;
    public string? ToName { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string HtmlBody { get; set; } = string.Empty;
    /// <summary>Optional plain-text version; generated from the HTML when empty.</summary>
    public string? TextBody { get; set; }
    public string? ReplyTo { get; set; }
}
