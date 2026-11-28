using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class DiscountCodeRepository(ApplicationDbContext context) : GenericRepository<DiscountCode>(context), IDiscountCodeRepository
{
    /// <summary>Codes are saved in upper case, so the lookup is a plain equality (index-friendly).</summary>
    public Task<DiscountCode?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        var normalized = Normalize(code);
        return Query().FirstOrDefaultAsync(d => d.Code == normalized, ct);
    }

    public static string Normalize(string code) => code.Trim().Replace(" ", string.Empty).ToUpperInvariant();
}
