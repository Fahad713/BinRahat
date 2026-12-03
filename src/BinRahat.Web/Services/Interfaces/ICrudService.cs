using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>
/// The standard admin operations for a simple table: a searchable page, one row, create, update,
/// and deactivate / restore (soft delete). Each table has its own interface deriving from this
/// (e.g. <c>IBrandAdminService</c>) and its own rules in the implementation.
/// </summary>
/// <typeparam name="TDto">What the admin reads (all columns plus IsActive and the audit columns).</typeparam>
/// <typeparam name="TEditDto">What the admin form sends.</typeparam>
public interface ICrudService<TDto, TEditDto>
{
    Task<PagedResultDto<TDto>> GetPageAsync(ListQueryDto query, CancellationToken ct = default);
    Task<TDto?> GetByIdAsync(int id, CancellationToken ct = default);
    /// <summary>Creates the row and returns its id.</summary>
    Task<ServiceResult<int>> CreateAsync(TEditDto dto, CancellationToken ct = default);
    /// <summary>Writes the form onto the row; only columns whose value changed are updated (Patch).</summary>
    Task<ServiceResult> UpdateAsync(int id, TEditDto dto, CancellationToken ct = default);
    /// <summary>Soft delete (false) or restore (true).</summary>
    Task<ServiceResult> SetActiveAsync(int id, bool isActive, CancellationToken ct = default);
}
