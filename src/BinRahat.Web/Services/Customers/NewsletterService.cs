using System.Linq.Expressions;
using System.Net.Mail;
using System.Text;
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

    // ---------- Admin ----------
    public async Task<PagedResultDto<SubscriberDto>> GetPageAsync(ListQueryDto query, CancellationToken ct = default)
    {
        var filters = new List<Expression<Func<NewsletterSubscriber, bool>>>();
        if (query.Status == ListStatusFilter.Active) filters.Add(s => s.IsActive);
        if (query.Status == ListStatusFilter.Inactive) filters.Add(s => !s.IsActive);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            filters.Add(s => s.Email.Contains(term));
        }

        var page = Math.Max(1, query.Page);
        var (items, total) = await repository.GetPageAsync(page, query.PageSize, filters, q => q.OrderByDescending(s => s.CreatedAt), includeInactive: true, ct);
        return new PagedResultDto<SubscriberDto> { Items = mapper.Map<List<SubscriberDto>>(items), Page = page, PageSize = query.PageSize, TotalCount = total };
    }

    public async Task<ServiceResult> UnsubscribeAsync(int id, CancellationToken ct = default)
    {
        var updated = await repository.PatchAsync(id, s => { s.IsActive = false; s.UnsubscribedAt ??= DateTime.UtcNow; }, ct);
        return updated is null ? ServiceResult.Failure("Subscriber not found.") : ServiceResult.Success();
    }

    public async Task<ServiceResult> ResubscribeAsync(int id, CancellationToken ct = default)
    {
        var updated = await repository.PatchAsync(id, s => { s.IsActive = true; s.UnsubscribedAt = null; }, ct);
        return updated is null ? ServiceResult.Failure("Subscriber not found.") : ServiceResult.Success();
    }

    public async Task<string> ExportCsvAsync(CancellationToken ct = default)
    {
        var rows = (await repository.GetAllAsync(ct: ct)).OrderBy(s => s.CreatedAt);
        var csv = new StringBuilder("email,source,subscribed_utc\r\n");
        foreach (var s in rows)
            csv.Append(Csv(s.Email)).Append(',').Append(Csv(s.Source)).Append(',').Append(s.CreatedAt.ToString("yyyy-MM-dd HH:mm")).Append("\r\n");
        return csv.ToString();
    }

    /// <summary>Quotes a CSV cell and stops spreadsheet formula injection.</summary>
    private static string Csv(string? value)
    {
        var v = value ?? string.Empty;
        if (v.Length > 0 && "=+-@".Contains(v[0])) v = "'" + v;
        return "\"" + v.Replace("\"", "\"\"") + "\"";
    }
}
