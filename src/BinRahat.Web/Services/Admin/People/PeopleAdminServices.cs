using AutoMapper;
using BinRahat.Web.Models.DTOs.Address;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Customer;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.DTOs.Staff;
using BinRahat.Web.Models.Entities.Identity;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BinRahat.Web.Services.Admin.People;

/// <inheritdoc cref="ICustomerAdminService"/>
public class CustomerAdminService(
    IUserRepository users,
    IOrderRepository orders,
    IAddressRepository addresses,
    IWishlistItemRepository wishlist,
    UserManager<ApplicationUser> userManager,
    IMapper mapper,
    ILogger<CustomerAdminService> logger) : ICustomerAdminService
{
    public async Task<PagedResultDto<CustomerSummaryDto>> GetPageAsync(ListQueryDto query, CancellationToken ct = default)
    {
        var page = Math.Max(1, query.Page);
        var (items, total) = await users.GetPageAsync(staff: false, query.Search, query.Status, page, query.PageSize, ct);
        var stats = await orders.GetCustomerStatsAsync(items.Select(u => u.Id), ct);

        var rows = mapper.Map<List<CustomerSummaryDto>>(items);
        foreach (var row in rows.Where(r => stats.ContainsKey(r.Id)))
            mapper.Map(stats[row.Id], row);

        return new PagedResultDto<CustomerSummaryDto> { Items = rows, Page = page, PageSize = query.PageSize, TotalCount = total };
    }

    public async Task<CustomerDetailDto?> GetAsync(string id, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(id, ct);
        if (user is null || (await users.GetRolesAsync([id], ct)).GetValueOrDefault(id)?.Any(AppRoles.IsStaffRole) == true) return null;

        var detail = mapper.Map<CustomerDetailDto>(user);
        if ((await orders.GetCustomerStatsAsync([id], ct)).TryGetValue(id, out var stats)) mapper.Map(stats, detail);

        var saved = await addresses.GetAllAsync(a => a.UserId == id, ct: ct);
        detail.Addresses = mapper.Map<List<AddressDto>>(saved.OrderByDescending(a => a.IsDefault).ThenBy(a => a.Id));
        var (recent, _) = await orders.GetForUserAsync(id, 1, 20, ct);
        detail.RecentOrders = mapper.Map<List<OrderSummaryDto>>(recent);
        detail.WishlistCount = await wishlist.CountAsync(w => w.UserId == id, ct: ct);
        return detail;
    }

    public async Task<ServiceResult> SetActiveAsync(string id, bool isActive, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return ServiceResult.Failure("Customer not found.");
        if ((await userManager.GetRolesAsync(user)).Any(AppRoles.IsStaffRole))
            return ServiceResult.Failure("This is a staff account. Manage it under Staff and roles.");

        user.IsActive = isActive;
        await userManager.UpdateAsync(user);
        // A new security stamp signs them out everywhere at the next check.
        if (!isActive) await userManager.UpdateSecurityStampAsync(user);
        logger.LogInformation("Customer {UserId} {State}", id, isActive ? "restored" : "deactivated");
        return ServiceResult.Success();
    }
}

/// <inheritdoc cref="IStaffService"/>
public class StaffService(
    IUserRepository users,
    UserManager<ApplicationUser> userManager,
    ICurrentUserService currentUser,
    IMapper mapper,
    ILogger<StaffService> logger) : IStaffService
{
    public async Task<PagedResultDto<StaffMemberDto>> GetPageAsync(ListQueryDto query, CancellationToken ct = default)
    {
        var page = Math.Max(1, query.Page);
        var (items, total) = await users.GetPageAsync(staff: true, query.Search, query.Status, page, query.PageSize, ct);
        var roles = await users.GetRolesAsync(items.Select(u => u.Id), ct);

        var rows = mapper.Map<List<StaffMemberDto>>(items);
        foreach (var row in rows)
        {
            row.Role = StaffRole(roles.GetValueOrDefault(row.Id));
            row.IsYou = row.Id == currentUser.UserId;
        }
        return new PagedResultDto<StaffMemberDto> { Items = rows, Page = page, PageSize = query.PageSize, TotalCount = total };
    }

    public async Task<StaffMemberDto?> GetAsync(string id, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(id, ct);
        if (user is null) return null;
        var roles = (await users.GetRolesAsync([id], ct)).GetValueOrDefault(id);
        if (roles?.Any(AppRoles.IsStaffRole) != true) return null;

        var dto = mapper.Map<StaffMemberDto>(user);
        dto.Role = StaffRole(roles);
        dto.IsYou = id == currentUser.UserId;
        return dto;
    }

    public async Task<Dictionary<string, int>> GetRoleCountsAsync(CancellationToken ct = default)
    {
        var counts = new Dictionary<string, int>();
        foreach (var role in AppRoles.StaffRoles) counts[role] = await users.CountActiveInRoleAsync(role, ct);
        return counts;
    }

    public async Task<ServiceResult<string>> CreateAsync(CreateStaffDto dto, CancellationToken ct = default)
    {
        if (!AppRoles.IsStaffRole(dto.Role)) return ServiceResult<string>.Failure("Choose a role.");
        var email = (dto.Email ?? string.Empty).Trim();
        if (await userManager.FindByEmailAsync(email) is ApplicationUser existing)
        {
            return (await userManager.GetRolesAsync(existing)).Any(AppRoles.IsStaffRole)
                ? ServiceResult<string>.Failure("This person is already on the staff list.")
                : ServiceResult<string>.Failure("A customer account already uses this email. Use a different email for the staff account.");
        }

        var user = mapper.Map<ApplicationUser>(dto);
        user.EmailConfirmed = true;
        var created = await userManager.CreateAsync(user, dto.Password);
        if (!created.Succeeded) return ServiceResult<string>.Failure(created.Errors.Select(e => e.Description).ToArray());

        await userManager.AddToRoleAsync(user, dto.Role);
        logger.LogInformation("Staff account {UserId} created as {Role}", user.Id, dto.Role);
        return ServiceResult<string>.Success(user.Id);
    }

    public async Task<ServiceResult> ChangeRoleAsync(string id, string role, CancellationToken ct = default)
    {
        if (!AppRoles.IsStaffRole(role)) return ServiceResult.Failure("Choose a role.");
        if (id == currentUser.UserId) return ServiceResult.Failure("You can't change your own role. Ask another admin.");

        var user = await userManager.FindByIdAsync(id);
        if (user is null) return ServiceResult.Failure("Staff member not found.");
        var current = await userManager.GetRolesAsync(user);
        if (!current.Any(AppRoles.IsStaffRole)) return ServiceResult.Failure("Staff member not found.");
        if (current.Contains(role)) return ServiceResult.Success();

        if (current.Contains(AppRoles.Admin) && await users.CountActiveInRoleAsync(AppRoles.Admin, ct) <= 1)
            return ServiceResult.Failure("This is the only admin. Make someone else an admin first.");

        await userManager.RemoveFromRolesAsync(user, current.Where(AppRoles.IsStaffRole));
        await userManager.AddToRoleAsync(user, role);
        await userManager.UpdateSecurityStampAsync(user); // new permissions apply at their next request check
        logger.LogInformation("Staff {UserId} is now {Role}", id, role);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> SetActiveAsync(string id, bool isActive, CancellationToken ct = default)
    {
        if (id == currentUser.UserId) return ServiceResult.Failure("You can't deactivate your own account.");
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return ServiceResult.Failure("Staff member not found.");
        var roles = await userManager.GetRolesAsync(user);
        if (!roles.Any(AppRoles.IsStaffRole)) return ServiceResult.Failure("Staff member not found.");
        if (!isActive && roles.Contains(AppRoles.Admin) && await users.CountActiveInRoleAsync(AppRoles.Admin, ct) <= 1)
            return ServiceResult.Failure("This is the only admin, so it can't be deactivated.");

        user.IsActive = isActive;
        await userManager.UpdateAsync(user);
        if (!isActive) await userManager.UpdateSecurityStampAsync(user);
        logger.LogInformation("Staff {UserId} {State}", id, isActive ? "restored" : "deactivated");
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> SetPasswordAsync(string id, string newPassword, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null || !(await userManager.GetRolesAsync(user)).Any(AppRoles.IsStaffRole))
            return ServiceResult.Failure("Staff member not found.");

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var reset = await userManager.ResetPasswordAsync(user, token, newPassword);
        if (!reset.Succeeded) return ServiceResult.Failure(reset.Errors.Select(e => e.Description).ToArray());

        await userManager.SetLockoutEndDateAsync(user, null);
        logger.LogInformation("Password set for staff {UserId} by {Admin}", id, currentUser.AuditName);
        return ServiceResult.Success();
    }

    private static string StaffRole(IEnumerable<string>? roles) =>
        AppRoles.StaffRoles.FirstOrDefault(r => roles?.Contains(r) == true) ?? string.Empty;
}
