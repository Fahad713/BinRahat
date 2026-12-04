using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.NewsletterSubscriber;

namespace BinRahat.Web.Services.Interfaces;

public interface INewsletterService
{
    Task<ServiceResult> SubscribeAsync(SubscribeNewsletterDto dto, CancellationToken ct = default);
    Task<int> CountActiveAsync(CancellationToken ct = default);

    // ---------- Admin ----------
    Task<PagedResultDto<SubscriberDto>> GetPageAsync(ListQueryDto query, CancellationToken ct = default);
    /// <summary>Stops sending to this email (kept on file as unsubscribed).</summary>
    Task<ServiceResult> UnsubscribeAsync(int id, CancellationToken ct = default);
    Task<ServiceResult> ResubscribeAsync(int id, CancellationToken ct = default);
    /// <summary>Active subscribers as CSV (email, source, date) for a mailing tool.</summary>
    Task<string> ExportCsvAsync(CancellationToken ct = default);
}
