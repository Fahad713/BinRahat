using BinRahat.Web.Models.Entities.Customers;

namespace BinRahat.Web.Repositories.Interfaces;

public interface INewsletterSubscriberRepository : IGenericRepository<NewsletterSubscriber>
{
    /// <summary>Finds a subscriber by email, including unsubscribed (inactive) ones.</summary>
    Task<NewsletterSubscriber?> GetByEmailAsync(string email, CancellationToken ct = default);
}
