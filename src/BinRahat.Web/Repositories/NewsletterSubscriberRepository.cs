using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class NewsletterSubscriberRepository(ApplicationDbContext context)
    : GenericRepository<NewsletterSubscriber>(context), INewsletterSubscriberRepository
{
    public Task<NewsletterSubscriber?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        Query(includeInactive: true).FirstOrDefaultAsync(s => s.Email == email, ct);
}
