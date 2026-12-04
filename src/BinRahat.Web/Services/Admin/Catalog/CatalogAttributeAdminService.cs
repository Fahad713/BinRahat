using System.Linq.Expressions;
using AutoMapper;
using BinRahat.Web.Models.DTOs.CatalogAttribute;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Catalog;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Admin.Catalog;

/// <summary>Option presets. The values are typed as text and kept as rows (removed values are deactivated, never deleted).</summary>
public class CatalogAttributeAdminService(ICatalogAttributeRepository attributes, IMapper mapper)
    : CrudService<CatalogAttribute, CatalogAttributeDto, CatalogAttributeEditDto>(attributes, mapper), ICatalogAttributeAdminService
{
    protected override string EntityName => "Attribute";

    protected override Expression<Func<CatalogAttribute, bool>> SearchFilter(string term) => a => a.Name.Contains(term);

    protected override Func<IQueryable<CatalogAttribute>, IOrderedQueryable<CatalogAttribute>> ListOrder => q => q.OrderBy(a => a.SortOrder).ThenBy(a => a.Name);

    protected override void Normalise(CatalogAttributeEditDto dto)
    {
        dto.Name = dto.Name.Trim();
        dto.ValuesText = OptionTextParser.FormatValues(OptionTextParser.ParseValues(dto.ValuesText));
    }

    protected override async Task<List<string>> ValidateAsync(CatalogAttributeEditDto dto, int? id, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.Name)) errors.Add("Enter a name, e.g. Size.");
        if (string.IsNullOrWhiteSpace(dto.ValuesText)) errors.Add("Add at least one value, e.g. S, M, L.");
        if (await attributes.ExistsAsync(a => a.Name == dto.Name && a.Id != (id ?? 0), includeInactive: true, ct))
            errors.Add($"There is already an attribute called {dto.Name}.");
        return errors;
    }

    public override async Task<CatalogAttributeDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await attributes.GetWithValuesAsync(id, ct);
        return entity is null ? null : Mapper.Map<CatalogAttributeDto>(entity);
    }

    public override async Task<ServiceResult<int>> CreateAsync(CatalogAttributeEditDto dto, CancellationToken ct = default)
    {
        var result = await base.CreateAsync(dto, ct);
        if (result.Succeeded) await SaveValuesAsync(result.Data, dto, ct);
        return result;
    }

    public override async Task<ServiceResult> UpdateAsync(int id, CatalogAttributeEditDto dto, CancellationToken ct = default)
    {
        var result = await base.UpdateAsync(id, dto, ct);
        if (result.Succeeded) await SaveValuesAsync(id, dto, ct);
        return result;
    }

    public async Task<IReadOnlyList<CatalogAttributeDto>> GetActiveAsync(CancellationToken ct = default) =>
        Mapper.Map<List<CatalogAttributeDto>>(await attributes.GetActiveWithValuesAsync(ct));

    private Task SaveValuesAsync(int id, CatalogAttributeEditDto dto, CancellationToken ct) =>
        attributes.ReplaceValuesAsync(id, OptionTextParser.ParseValues(dto.ValuesText).Select(v => (v.Value, v.ColorHex)).ToList(), ct);
}
