using System.Net.Mail;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.NewsletterSubscriber;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Customers;

public class NewsletterService(INewsletterSubscriberRepository repository, IMapper mapper) : INewsletterService
{
    public async Task<ServiceResult> SubscribeAsync(SubscribeNewsletterDto dto, CancellationToken ct = default)
    {
        var email = dto.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!MailAddress.TryCreate(email, out _)) return ServiceResult.Failure("Enter a valid email address.");

        var existing = await repository.GetByEmailAsync(email, ct);
        if (existing is not null)
        {
            if (!existing.IsActive)
            {
                // Previously unsubscribed: switch it back on instead of adding a duplicate row.
                await repository.PatchAsync(existing.Id, s => { s.IsActive = true; s.UnsubscribedAt = null; }, ct);
            }
            return ServiceResult.Success();
        }

        await repository.PostAsync(mapper.Map<NewsletterSubscriber>(dto), ct);
        return ServiceResult.Success();
    }

    public Task<int> CountActiveAsync(CancellationToken ct = default) => repository.CountAsync(ct: ct);
}
