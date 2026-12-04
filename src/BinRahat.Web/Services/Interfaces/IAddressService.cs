using BinRahat.Web.Models.DTOs.Address;
using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>The signed-in customer's saved delivery addresses. One of them is the default used at checkout.</summary>
public interface IAddressService
{
    Task<IReadOnlyList<AddressDto>> GetMineAsync(CancellationToken ct = default);
    Task<AddressDto?> GetMineAsync(int id, CancellationToken ct = default);
    /// <summary>The default address (or the newest one), used to fill in checkout.</summary>
    Task<AddressDto?> GetDefaultAsync(CancellationToken ct = default);
    Task<ServiceResult<int>> CreateAsync(AddressEditDto dto, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(int id, AddressEditDto dto, CancellationToken ct = default);
    Task<ServiceResult> SetDefaultAsync(int id, CancellationToken ct = default);
    /// <summary>Removes (deactivates) an address. If it was the default, the next one becomes the default.</summary>
    Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default);
}
