using System.Linq.Expressions;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Brand;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Content;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace BinRahat.Web.Services.Admin.Catalog;

public class BrandAdminService(IBrandRepository brands, IMapper mapper, IMemoryCache cache)
    : CrudService<Brand, BrandAdminDto, BrandEditDto>(brands, mapper), IBrandAdminService
{
    protected override string EntityName => "Brand";

    protected override Expression<Func<Brand, bool>> SearchFilter(string term) => b => b.Name.Contains(term) || b.Slug.Contains(term);

    protected override Func<IQueryable<Brand>, IOrderedQueryable<Brand>> ListOrder => q => q.OrderBy(b => b.SortOrder).ThenBy(b => b.Name);

    protected override void Normalise(BrandEditDto dto)
    {
        dto.Name = dto.Name.Trim();
        dto.Slug = SlugHelper.Generate(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Name : dto.Slug);
    }

    protected override async Task<List<string>> ValidateAsync(BrandEditDto dto, int? id, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.Name)) errors.Add("Enter the brand name.");
        if (await brands.ExistsAsync(b => b.Slug == dto.Slug && b.Id != (id ?? 0), includeInactive: true, ct))
            errors.Add($"Another brand already uses the link \"{dto.Slug}\".");
        return errors;
    }

    protected override Task AfterChangeAsync(CancellationToken ct)
    {
        cache.Remove(HomeContentService.BrandsCacheKey);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<BrandAdminDto>> GetActiveAsync(CancellationToken ct = default)
    {
        var list = await brands.GetAllAsync(ct: ct);
        return Mapper.Map<List<BrandAdminDto>>(list.OrderBy(b => b.Name));
    }
}
