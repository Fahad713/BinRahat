using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="OtpCode"/>.</summary>
public interface IOtpCodeRepository : IGenericRepository<OtpCode>
{
    /// <summary>The newest code for this phone, purpose and reference (e.g. an order number).</summary>
    Task<OtpCode?> GetLatestAsync(string phone, OtpPurpose purpose, string? reference, CancellationToken ct = default);
}
