using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Customers;

public class NewsletterSubscriber : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string? Source { get; set; }
    public DateTime? UnsubscribedAt { get; set; }
}
