using BinRahat.Web.Models.DTOs.Dashboard;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>The numbers and lists on the admin dashboard.</summary>
public interface IAdminDashboardService
{
    Task<DashboardDto> GetAsync(CancellationToken ct = default);
}
