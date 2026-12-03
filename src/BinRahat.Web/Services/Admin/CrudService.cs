using System.Linq.Expressions;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Admin;

/// <summary>
/// Shared implementation of <see cref="ICrudService{TDto,TEditDto}"/>. A table's service inherits it and
/// overrides only what is special: search, sort order, validation, clean-up before saving and cache clearing.
/// All copying between DTOs and entities goes through AutoMapper.
/// </summary>
public abstract class CrudService<TEntity, TDto, TEditDto>(IGenericRepository<TEntity> repository, IMapper mapper)
    : ICrudService<TDto, TEditDto>
    where TEntity : BaseEntity
    where TEditDto : class
{
    protected IGenericRepository<TEntity> Repository { get; } = repository;
    protected IMapper Mapper { get; } = mapper;

    /// <summary>"Brand", "Discount code": used in messages.</summary>
    protected abstract string EntityName { get; }

    // ---------- Hooks ----------
    /// <summary>Rows matching the admin search box.</summary>
    protected virtual Expression<Func<TEntity, bool>>? SearchFilter(string term) => null;

    /// <summary>Sort order of the list (newest first when null).</summary>
    protected virtual Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? ListOrder => null;

    /// <summary>Trims and normalises the form (e.g. builds the slug) before it is validated.</summary>
    protected virtual void Normalise(TEditDto dto) { }

    /// <summary>Business rules. Return the problems to show the admin (empty when fine).</summary>
    protected virtual Task<List<string>> ValidateAsync(TEditDto dto, int? id, CancellationToken ct) => Task.FromResult(new List<string>());

    /// <summary>Last changes to the entity before it is saved (e.g. set a publish date).</summary>
    protected virtual void BeforeSave(TEntity entity, bool isNew) { }

    /// <summary>Runs after any change, e.g. to clear a cache the storefront uses.</summary>
    protected virtual Task AfterChangeAsync(CancellationToken ct) => Task.CompletedTask;

    // ---------- Reads ----------
    public virtual async Task<PagedResultDto<TDto>> GetPageAsync(ListQueryDto query, CancellationToken ct = default)
    {
        var filters = new List<Expression<Func<TEntity, bool>>>();
        if (query.Status == ListStatusFilter.Active) filters.Add(e => e.IsActive);
        if (query.Status == ListStatusFilter.Inactive) filters.Add(e => !e.IsActive);
        if (!string.IsNullOrWhiteSpace(query.Search) && SearchFilter(query.Search.Trim()) is { } search) filters.Add(search);

        var page = Math.Max(1, query.Page);
        var (items, total) = await Repository.GetPageAsync(page, query.PageSize, filters, ListOrder, includeInactive: true, ct);
        return new PagedResultDto<TDto>
        {
            Items = Mapper.Map<List<TDto>>(items),
            Page = page,
            PageSize = query.PageSize,
            TotalCount = total
        };
    }

    public virtual async Task<TDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await Repository.GetByIdAsync(id, includeInactive: true, ct);
        return entity is null ? default : Mapper.Map<TDto>(entity);
    }

    // ---------- Post ----------
    public virtual async Task<ServiceResult<int>> CreateAsync(TEditDto dto, CancellationToken ct = default)
    {
        Normalise(dto);
        var errors = await ValidateAsync(dto, null, ct);
        if (errors.Count > 0) return ServiceResult<int>.Failure(errors.ToArray());

        var entity = Mapper.Map<TEntity>(dto);
        BeforeSave(entity, isNew: true);
        await Repository.PostAsync(entity, ct);
        await AfterChangeAsync(ct);
        return ServiceResult<int>.Success(entity.Id);
    }

    // ---------- Patch ----------
    public virtual async Task<ServiceResult> UpdateAsync(int id, TEditDto dto, CancellationToken ct = default)
    {
        Normalise(dto);
        var errors = await ValidateAsync(dto, id, ct);
        if (errors.Count > 0) return ServiceResult.Failure(errors.ToArray());

        var updated = await Repository.PatchAsync(id, entity =>
        {
            Mapper.Map(dto, entity);
            BeforeSave(entity, isNew: false);
        }, ct);
        if (updated is null) return ServiceResult.Failure($"{EntityName} not found.");

        await AfterChangeAsync(ct);
        return ServiceResult.Success();
    }

    // ---------- Delete (soft) / restore ----------
    public virtual async Task<ServiceResult> SetActiveAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var done = isActive ? await Repository.RestoreAsync(id, ct) : await Repository.DeleteAsync(id, ct);
        if (!done) return ServiceResult.Failure($"{EntityName} not found.");
        await AfterChangeAsync(ct);
        return ServiceResult.Success();
    }
}
