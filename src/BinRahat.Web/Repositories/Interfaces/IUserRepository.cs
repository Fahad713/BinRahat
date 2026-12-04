using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Entities.Identity;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>
/// Read queries over sign-in accounts (customers and staff) for the admin. Creating users, passwords and
/// roles go through ASP.NET Identity's UserManager in the services, which hashes and validates them.
/// </summary>
public interface IUserRepository
{
    /// <summary>One page of customers (accounts with no staff role) or of staff, by name, email or phone.</summary>
    Task<(IReadOnlyList<ApplicationUser> Items, int TotalCount)> GetPageAsync(
        bool staff, string? search, ListStatusFilter status, int page, int pageSize, CancellationToken ct = default);

    Task<ApplicationUser?> GetByIdAsync(string id, CancellationToken ct = default);

    /// <summary>Role names of each user (user id → roles).</summary>
    Task<Dictionary<string, List<string>>> GetRolesAsync(IEnumerable<string> userIds, CancellationToken ct = default);

    /// <summary>Customer accounts created since this UTC time.</summary>
    Task<int> CountCustomersSinceAsync(DateTime sinceUtc, CancellationToken ct = default);

    /// <summary>Active accounts that have this role.</summary>
    Task<int> CountActiveInRoleAsync(string role, CancellationToken ct = default);
}
