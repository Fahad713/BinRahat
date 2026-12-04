using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Customer;
using BinRahat.Web.Models.DTOs.Staff;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Admin view of customer accounts.</summary>
public interface ICustomerAdminService
{
    Task<PagedResultDto<CustomerSummaryDto>> GetPageAsync(ListQueryDto query, CancellationToken ct = default);
    Task<CustomerDetailDto?> GetAsync(string id, CancellationToken ct = default);
    /// <summary>Deactivating stops the customer signing in (their orders stay); restoring lets them back in.</summary>
    Task<ServiceResult> SetActiveAsync(string id, bool isActive, CancellationToken ct = default);
}

/// <summary>Staff accounts and their roles (Admin only).</summary>
public interface IStaffService
{
    Task<PagedResultDto<StaffMemberDto>> GetPageAsync(ListQueryDto query, CancellationToken ct = default);
    Task<StaffMemberDto?> GetAsync(string id, CancellationToken ct = default);
    /// <summary>How many active accounts each staff role has.</summary>
    Task<Dictionary<string, int>> GetRoleCountsAsync(CancellationToken ct = default);
    Task<ServiceResult<string>> CreateAsync(CreateStaffDto dto, CancellationToken ct = default);
    Task<ServiceResult> ChangeRoleAsync(string id, string role, CancellationToken ct = default);
    Task<ServiceResult> SetActiveAsync(string id, bool isActive, CancellationToken ct = default);
    /// <summary>Sets a new password for a staff member (e.g. they forgot it).</summary>
    Task<ServiceResult> SetPasswordAsync(string id, string newPassword, CancellationToken ct = default);
}
