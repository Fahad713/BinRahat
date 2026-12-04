using BinRahat.Web.Data;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Entities.Identity;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class UserRepository(ApplicationDbContext context) : IUserRepository
{
    private IQueryable<string> StaffUserIds() =>
        from ur in context.UserRoles
        join r in context.Roles on ur.RoleId equals r.Id
        where AppRoles.StaffRoles.Contains(r.Name!)
        select ur.UserId;

    public async Task<(IReadOnlyList<ApplicationUser> Items, int TotalCount)> GetPageAsync(
        bool staff, string? search, ListStatusFilter status, int page, int pageSize, CancellationToken ct = default)
    {
        var staffIds = StaffUserIds();
        var query = context.Users.AsNoTracking()
            .Where(u => staff ? staffIds.Contains(u.Id) : !staffIds.Contains(u.Id));

        if (status == ListStatusFilter.Active) query = query.Where(u => u.IsActive);
        if (status == ListStatusFilter.Inactive) query = query.Where(u => !u.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.FullName.Contains(term) || (u.Email != null && u.Email.Contains(term)) || (u.PhoneNumber != null && u.PhoneNumber.Contains(term)));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((Math.Max(1, page) - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    public Task<ApplicationUser?> GetByIdAsync(string id, CancellationToken ct = default) =>
        context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<Dictionary<string, List<string>>> GetRolesAsync(IEnumerable<string> userIds, CancellationToken ct = default)
    {
        var ids = userIds.ToList();
        var rows = await (from ur in context.UserRoles
                          join r in context.Roles on ur.RoleId equals r.Id
                          where ids.Contains(ur.UserId)
                          select new { ur.UserId, r.Name }).ToListAsync(ct);
        return rows.GroupBy(x => x.UserId).ToDictionary(g => g.Key, g => g.Select(x => x.Name!).ToList());
    }

    public Task<int> CountCustomersSinceAsync(DateTime sinceUtc, CancellationToken ct = default)
    {
        var staffIds = StaffUserIds();
        return context.Users.CountAsync(u => u.CreatedAt >= sinceUtc && !staffIds.Contains(u.Id), ct);
    }

    public Task<int> CountActiveInRoleAsync(string role, CancellationToken ct = default) =>
        (from ur in context.UserRoles
         join r in context.Roles on ur.RoleId equals r.Id
         join u in context.Users on ur.UserId equals u.Id
         where r.Name == role && u.IsActive
         select u.Id).CountAsync(ct);
}
