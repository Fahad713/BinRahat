using System.Linq.Expressions;
using BinRahat.Web.Data;
using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

/// <inheritdoc cref="IGenericRepository{TEntity}"/>
public class GenericRepository<TEntity>(ApplicationDbContext context) : IGenericRepository<TEntity>
    where TEntity : BaseEntity
{
    protected readonly ApplicationDbContext Context = context;
    protected readonly DbSet<TEntity> Set = context.Set<TEntity>();

    // ---------- Get ----------
    public virtual IQueryable<TEntity> Query(bool includeInactive = false)
    {
        var query = Set.AsNoTracking();
        return includeInactive ? query : query.Where(e => e.IsActive);
    }

    public virtual Task<TEntity?> GetByIdAsync(int id, bool includeInactive = false, CancellationToken ct = default) =>
        Query(includeInactive).FirstOrDefaultAsync(e => e.Id == id, ct);

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? predicate = null, bool includeInactive = false, CancellationToken ct = default)
    {
        var query = Query(includeInactive);
        if (predicate is not null) query = query.Where(predicate);
        return await query.ToListAsync(ct);
    }

    public virtual Task<TEntity?> GetFirstAsync(
        Expression<Func<TEntity, bool>> predicate, bool includeInactive = false, CancellationToken ct = default) =>
        Query(includeInactive).FirstOrDefaultAsync(predicate, ct);

    public virtual Task<bool> ExistsAsync(
        Expression<Func<TEntity, bool>> predicate, bool includeInactive = false, CancellationToken ct = default) =>
        Query(includeInactive).AnyAsync(predicate, ct);

    public virtual Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? predicate = null, bool includeInactive = false, CancellationToken ct = default) =>
        predicate is null ? Query(includeInactive).CountAsync(ct) : Query(includeInactive).CountAsync(predicate, ct);

    public virtual async Task<(IReadOnlyList<TEntity> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        IEnumerable<Expression<Func<TEntity, bool>>>? filters = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        bool includeInactive = true,
        CancellationToken ct = default)
    {
        var query = ListQuery(includeInactive);
        foreach (var filter in filters ?? []) query = query.Where(filter);

        var total = await query.CountAsync(ct);
        var ordered = orderBy is null ? query.OrderByDescending(e => e.Id) : orderBy(query);
        var size = Math.Clamp(pageSize, 1, 200);
        var items = await ordered.Skip((Math.Max(1, page) - 1) * size).Take(size).ToListAsync(ct);
        return (items, total);
    }

    /// <summary>The query behind <see cref="GetPageAsync"/>; override to include related rows.</summary>
    protected virtual IQueryable<TEntity> ListQuery(bool includeInactive) => Query(includeInactive);

    // ---------- Post ----------
    public virtual async Task<TEntity> PostAsync(TEntity entity, CancellationToken ct = default)
    {
        await Set.AddAsync(entity, ct);
        await Context.SaveChangesAsync(ct);
        return entity;
    }

    public virtual async Task PostRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct = default)
    {
        await Set.AddRangeAsync(entities, ct);
        await Context.SaveChangesAsync(ct);
    }

    // ---------- Put ----------
    public virtual async Task<TEntity> PutAsync(TEntity entity, CancellationToken ct = default)
    {
        DetachLocal(entity.Id);
        Set.Update(entity);
        await Context.SaveChangesAsync(ct);
        return entity;
    }

    // ---------- Patch ----------
    public virtual async Task<TEntity?> PatchAsync(int id, Action<TEntity> applyChanges, CancellationToken ct = default)
    {
        // Tracked load: EF compares old and new values and updates only changed columns.
        var entity = await Set.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (entity is null) return null;

        applyChanges(entity);
        await Context.SaveChangesAsync(ct);
        return entity;
    }

    // ---------- Delete (soft) ----------
    public virtual Task<bool> DeleteAsync(int id, CancellationToken ct = default) => SetActiveAsync(id, false, ct);

    public virtual Task<bool> RestoreAsync(int id, CancellationToken ct = default) => SetActiveAsync(id, true, ct);

    private async Task<bool> SetActiveAsync(int id, bool isActive, CancellationToken ct)
    {
        var entity = await Set.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (entity is null) return false;

        entity.IsActive = isActive;
        await Context.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>Avoids "already tracked" errors when a detached copy is passed to Put.</summary>
    private void DetachLocal(int id)
    {
        var local = Set.Local.FirstOrDefault(e => e.Id == id);
        if (local is not null) Context.Entry(local).State = EntityState.Detached;
    }
}
