using AutoMapper;
using BinRahat.Web.Models.DTOs.Address;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Customers;

/// <inheritdoc cref="IAddressService"/>
public class AddressService(IAddressRepository addresses, ICurrentUserService currentUser, IMapper mapper) : IAddressService
{
    public const int MaxAddresses = 10;
    private const string NotFound = "Address not found.";

    public async Task<IReadOnlyList<AddressDto>> GetMineAsync(CancellationToken ct = default)
    {
        if (currentUser.UserId is not string userId) return [];
        var list = await addresses.GetAllAsync(a => a.UserId == userId, ct: ct);
        return mapper.Map<List<AddressDto>>(list.OrderByDescending(a => a.IsDefault).ThenByDescending(a => a.Id));
    }

    public async Task<AddressDto?> GetMineAsync(int id, CancellationToken ct = default)
    {
        var address = await OwnAsync(id, ct);
        return address is null ? null : mapper.Map<AddressDto>(address);
    }

    public async Task<AddressDto?> GetDefaultAsync(CancellationToken ct = default) => (await GetMineAsync(ct)).FirstOrDefault();

    public async Task<ServiceResult<int>> CreateAsync(AddressEditDto dto, CancellationToken ct = default)
    {
        if (currentUser.UserId is not string userId) return ServiceResult<int>.Failure("Please sign in again.");
        var errors = Normalise(dto);
        var count = await addresses.CountAsync(a => a.UserId == userId, ct: ct);
        if (count >= MaxAddresses) errors.Add($"You can save up to {MaxAddresses} addresses. Remove one first.");
        if (errors.Count > 0) return ServiceResult<int>.Failure(errors.ToArray());

        var address = mapper.Map<Address>(dto);
        address.UserId = userId;
        address.IsDefault = dto.IsDefault || count == 0;
        await addresses.PostAsync(address, ct);
        if (address.IsDefault) await ClearOtherDefaultsAsync(userId, address.Id, ct);
        return ServiceResult<int>.Success(address.Id);
    }

    public async Task<ServiceResult> UpdateAsync(int id, AddressEditDto dto, CancellationToken ct = default)
    {
        var address = await OwnAsync(id, ct);
        if (address is null) return ServiceResult.Failure(NotFound);
        var errors = Normalise(dto);
        if (errors.Count > 0) return ServiceResult.Failure(errors.ToArray());

        dto.IsDefault = dto.IsDefault || address.IsDefault; // unticking alone doesn't leave the customer with no default
        await addresses.PatchAsync(id, a => mapper.Map(dto, a), ct);
        if (dto.IsDefault) await ClearOtherDefaultsAsync(address.UserId, id, ct);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> SetDefaultAsync(int id, CancellationToken ct = default)
    {
        var address = await OwnAsync(id, ct);
        if (address is null) return ServiceResult.Failure(NotFound);
        await addresses.PatchAsync(id, a => a.IsDefault = true, ct);
        await ClearOtherDefaultsAsync(address.UserId, id, ct);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var address = await OwnAsync(id, ct);
        if (address is null) return ServiceResult.Failure(NotFound);

        await addresses.PatchAsync(id, a => { a.IsActive = false; a.IsDefault = false; }, ct);
        if (address.IsDefault)
        {
            var next = (await addresses.GetAllAsync(a => a.UserId == address.UserId, ct: ct)).OrderByDescending(a => a.Id).FirstOrDefault();
            if (next is not null) await addresses.PatchAsync(next.Id, a => a.IsDefault = true, ct);
        }
        return ServiceResult.Success();
    }

    private async Task<Address?> OwnAsync(int id, CancellationToken ct) =>
        currentUser.UserId is string userId ? await addresses.GetFirstAsync(a => a.Id == id && a.UserId == userId, ct: ct) : null;

    private async Task ClearOtherDefaultsAsync(string userId, int keepId, CancellationToken ct)
    {
        foreach (var other in await addresses.GetAllAsync(a => a.UserId == userId && a.IsDefault && a.Id != keepId, ct: ct))
            await addresses.PatchAsync(other.Id, a => a.IsDefault = false, ct);
    }

    private static List<string> Normalise(AddressEditDto dto)
    {
        var errors = new List<string>();
        dto.Label = string.IsNullOrWhiteSpace(dto.Label) ? "Home" : dto.Label.Trim();
        dto.FullName = dto.FullName?.Trim() ?? string.Empty;
        dto.AddressLine1 = dto.AddressLine1?.Trim() ?? string.Empty;
        dto.AddressLine2 = string.IsNullOrWhiteSpace(dto.AddressLine2) ? null : dto.AddressLine2.Trim();
        dto.City = dto.City?.Trim() ?? string.Empty;
        dto.Province = string.IsNullOrWhiteSpace(dto.Province) ? null : dto.Province.Trim();
        dto.PostalCode = string.IsNullOrWhiteSpace(dto.PostalCode) ? null : dto.PostalCode.Trim();

        var phone = PhoneNumberHelper.NormalizePakistaniMobile(dto.Phone ?? string.Empty);
        if (phone is null) errors.Add("Enter a Pakistani mobile number, e.g. 0300 1234567.");
        else dto.Phone = phone;
        if (dto.FullName.Length == 0) errors.Add("Enter the name of the person receiving the parcel.");
        if (dto.AddressLine1.Length < 5) errors.Add("Enter the street address.");
        if (dto.City.Length == 0) errors.Add("Enter the city.");
        return errors;
    }
}
