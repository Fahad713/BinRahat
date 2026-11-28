using BinRahat.Web.Models.Entities.Sales;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="DiscountCode"/>.</summary>
public interface IDiscountCodeRepository : IGenericRepository<DiscountCode>
{
    /// <summary>An active code, ignoring upper/lower case and spaces.</summary>
    Task<DiscountCode?> GetByCodeAsync(string code, CancellationToken ct = default);
}
