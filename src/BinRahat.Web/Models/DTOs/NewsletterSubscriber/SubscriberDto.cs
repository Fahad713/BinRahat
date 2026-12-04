namespace BinRahat.Web.Models.DTOs.NewsletterSubscriber;

/// <summary>A newsletter subscriber in the admin list.</summary>
public class SubscriberDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Source { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UnsubscribedAt { get; set; }
    public bool IsActive { get; set; }
}
