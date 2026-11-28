namespace BinRahat.Web.Models.DTOs.NewsletterSubscriber;

public class SubscribeNewsletterDto
{
    public string Email { get; set; } = string.Empty;
    /// <summary>Where the form was submitted, e.g. "footer" or "home".</summary>
    public string? Source { get; set; }
}
