using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.NewsletterSubscriber;

namespace BinRahat.Web.Services.Interfaces;

public interface INewsletterService
{
    Task<ServiceResult> SubscribeAsync(SubscribeNewsletterDto dto, CancellationToken ct = default);
    Task<int> CountActiveAsync(CancellationToken ct = default);
}
