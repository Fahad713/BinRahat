using BinRahat.Web.Models.DTOs.Category;
using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Category business rules. Also the reference example of the Get/Post/Put/Patch/Delete flow.</summary>
public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<CategoryDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<CategoryMenuItemDto>> GetMenuAsync(CancellationToken ct = default);

    /// <summary>Active top-level categories shown in the menu, in sort order (category tiles).</summary>
    Task<IReadOnlyList<CategoryDto>> GetTopLevelAsync(CancellationToken ct = default);

    Task<ServiceResult<CategoryDto>> CreateAsync(CreateCategoryDto dto, CancellationToken ct = default);
    Task<ServiceResult<CategoryDto>> UpdateAsync(UpdateCategoryDto dto, CancellationToken ct = default);
    Task<ServiceResult<CategoryDto>> PatchAsync(int id, PatchCategoryDto dto, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default);

    /// <summary>Re-activates a deactivated category (its parent must be active).</summary>
    Task<ServiceResult> RestoreAsync(int id, CancellationToken ct = default);

    /// <summary>Admin: every category (deactivated ones too) as a tree, parents followed by their children, with product counts.</summary>
    Task<IReadOnlyList<CategoryAdminDto>> GetAdminTreeAsync(CancellationToken ct = default);
}
