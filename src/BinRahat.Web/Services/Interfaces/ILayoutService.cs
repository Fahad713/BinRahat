using BinRahat.Web.Models.ViewModels.Shared;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Builds the data for the shared header and footer.</summary>
public interface ILayoutService
{
    Task<SiteHeaderViewModel> GetHeaderAsync(CancellationToken ct = default);
    Task<SiteFooterViewModel> GetFooterAsync(CancellationToken ct = default);
}
