using AutoMapper;
using BinRahat.Web.Models.DTOs.Category;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace BinRahat.Web.Services.Catalog;

/// <summary>
/// Category rules: unique slugs, no self-parenting, menu caching.
/// This is the reference example of Controller → Service → Repository with AutoMapper.
/// </summary>
public class CategoryService(
    ICategoryRepository repository,
    IMapper mapper,
    IMemoryCache cache) : ICategoryService
{
    private const string MenuCacheKey = "category-menu";

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        var categories = await repository.GetAllAsync(includeInactive: includeInactive, ct: ct);
        return mapper.Map<List<CategoryDto>>(categories.OrderBy(c => c.SortOrder).ThenBy(c => c.Name));
    }

    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var category = await repository.GetByIdAsync(id, includeInactive: true, ct);
        return category is null ? null : mapper.Map<CategoryDto>(category);
    }

    public async Task<IReadOnlyList<CategoryMenuItemDto>> GetMenuAsync(CancellationToken ct = default)
    {
        if (cache.TryGetValue(MenuCacheKey, out List<CategoryMenuItemDto>? cached) && cached is not null) return cached;

        var tree = await repository.GetMenuTreeAsync(ct);
        var menu = mapper.Map<List<CategoryMenuItemDto>>(tree);
        cache.Set(MenuCacheKey, menu, TimeSpan.FromMinutes(10));
        return menu;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetTopLevelAsync(CancellationToken ct = default)
    {
        var categories = await repository.GetAllAsync(c => c.ParentCategoryId == null && c.ShowInMenu, ct: ct);
        return mapper.Map<List<CategoryDto>>(categories.OrderBy(c => c.SortOrder).ThenBy(c => c.Name));
    }

    // ---------- Post ----------
    public async Task<ServiceResult<CategoryDto>> CreateAsync(CreateCategoryDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) return ServiceResult<CategoryDto>.Failure("Name is required.");

        var slug = SlugHelper.Generate(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Name : dto.Slug);
        if (await repository.SlugExistsAsync(slug, ct: ct))
            return ServiceResult<CategoryDto>.Failure($"Another category already uses the link \"{slug}\".");

        if (dto.ParentCategoryId is int parentId && !await repository.ExistsAsync(c => c.Id == parentId, ct: ct))
            return ServiceResult<CategoryDto>.Failure("The parent category does not exist.");

        var entity = mapper.Map<Category>(dto);
        entity.Slug = slug;
        await repository.PostAsync(entity, ct);

        cache.Remove(MenuCacheKey);
        return ServiceResult<CategoryDto>.Success(mapper.Map<CategoryDto>(entity));
    }

    // ---------- Put ----------
    public async Task<ServiceResult<CategoryDto>> UpdateAsync(UpdateCategoryDto dto, CancellationToken ct = default)
    {
        if (!await repository.ExistsAsync(c => c.Id == dto.Id, includeInactive: true, ct))
            return ServiceResult<CategoryDto>.Failure("Category not found.");
        if (dto.ParentCategoryId == dto.Id)
            return ServiceResult<CategoryDto>.Failure("A category cannot be its own parent.");

        dto.Slug = SlugHelper.Generate(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Name : dto.Slug);
        if (await repository.SlugExistsAsync(dto.Slug, dto.Id, ct))
            return ServiceResult<CategoryDto>.Failure($"Another category already uses the link \"{dto.Slug}\".");

        var entity = mapper.Map<Category>(dto);
        await repository.PutAsync(entity, ct);

        cache.Remove(MenuCacheKey);
        return ServiceResult<CategoryDto>.Success(mapper.Map<CategoryDto>(entity));
    }

    // ---------- Patch ----------
    public async Task<ServiceResult<CategoryDto>> PatchAsync(int id, PatchCategoryDto dto, CancellationToken ct = default)
    {
        if (dto.ParentCategoryId == id)
            return ServiceResult<CategoryDto>.Failure("A category cannot be its own parent.");

        if (dto.Slug is not null)
        {
            dto.Slug = SlugHelper.Generate(dto.Slug);
            if (await repository.SlugExistsAsync(dto.Slug, id, ct))
                return ServiceResult<CategoryDto>.Failure($"Another category already uses the link \"{dto.Slug}\".");
        }

        // Only the fields that were sent (not null) are copied onto the entity.
        var entity = await repository.PatchAsync(id, category => mapper.Map(dto, category), ct);
        if (entity is null) return ServiceResult<CategoryDto>.Failure("Category not found.");

        cache.Remove(MenuCacheKey);
        return ServiceResult<CategoryDto>.Success(mapper.Map<CategoryDto>(entity));
    }

    // ---------- Delete (soft) ----------
    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        if (await repository.ExistsAsync(c => c.ParentCategoryId == id, ct: ct))
            return ServiceResult.Failure("Deactivate or move its sub-categories first.");

        var deleted = await repository.DeleteAsync(id, ct);
        if (!deleted) return ServiceResult.Failure("Category not found.");

        cache.Remove(MenuCacheKey);
        return ServiceResult.Success();
    }
}
