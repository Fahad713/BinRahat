using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class OtpCodeRepository(ApplicationDbContext context) : GenericRepository<OtpCode>(context), IOtpCodeRepository
{
    public Task<OtpCode?> GetLatestAsync(string phone, OtpPurpose purpose, string? reference, CancellationToken ct = default) =>
        Query()
            .Where(o => o.Phone == phone && o.Purpose == purpose && o.Reference == reference)
            .OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
            .FirstOrDefaultAsync(ct);
}
