using System.Linq.Expressions;
using AutoMapper;
using BinRahat.Web.Models.DTOs.DiscountCode;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Admin.Marketing;

/// <summary>Discount codes: codes are stored in capitals and must be unique; amounts and dates must make sense.</summary>
public class DiscountCodeAdminService(IDiscountCodeRepository codes, IMapper mapper)
    : CrudService<DiscountCode, DiscountCodeAdminDto, DiscountCodeEditDto>(codes, mapper), IDiscountCodeAdminService
{
    protected override string EntityName => "Discount code";

    protected override Expression<Func<DiscountCode, bool>> SearchFilter(string term) =>
        d => d.Code.Contains(term) || (d.Description != null && d.Description.Contains(term));

    protected override void Normalise(DiscountCodeEditDto dto)
    {
        dto.Code = new string((dto.Code ?? string.Empty).Trim().ToUpperInvariant().Where(c => !char.IsWhiteSpace(c)).ToArray());
        dto.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
    }

    protected override async Task<List<string>> ValidateAsync(DiscountCodeEditDto dto, int? id, CancellationToken ct)
    {
        var errors = new List<string>();
        if (dto.Code.Length < 3) errors.Add("Use at least 3 letters or numbers for the code.");
        if (dto.Code.Any(c => !char.IsLetterOrDigit(c) && c != '-' && c != '_')) errors.Add("Use only letters, numbers, - and _ in the code.");
        if (dto.Value <= 0) errors.Add("Enter how much the code takes off.");
        if (dto.Type == DiscountType.Percentage && dto.Value > 100) errors.Add("A percentage can't be more than 100.");
        if (dto.MinimumOrderAmount < 0 || dto.MaximumDiscountAmount < 0) errors.Add("Amounts can't be negative.");
        if (dto.UsageLimit is < 1) errors.Add("The usage limit must be at least 1 (leave it empty for no limit).");
        if (dto.StartsAt is DateTime start && dto.EndsAt is DateTime end && end <= start) errors.Add("The end date must be after the start date.");
        if (await codes.ExistsAsync(d => d.Code == dto.Code && d.Id != (id ?? 0), includeInactive: true, ct))
            errors.Add($"The code {dto.Code} already exists.");
        return errors;
    }
}
