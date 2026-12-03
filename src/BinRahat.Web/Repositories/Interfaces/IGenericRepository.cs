using System.Linq.Expressions;
using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>
/// The five standard data operations for any table: Get, Post, Put, Patch and (soft) Delete.
/// Reads return only active rows unless <c>includeInactive</c> is true.
/// Every entity repository inherits these, and adds its own LINQ helpers.
/// </summary>
public interface IGenericRepository<TEntity> where TEntity : BaseEntity
{
    // ---------- Get ----------
    Task<TEntity?> GetByIdAsync(int id, bool includeInactive = false, CancellationToken ct = default);

    Task<IReadOnlyList<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        bool includeInactive = false,
        CancellationToken ct = default);

    Task<TEntity?> GetFirstAsync(
        Expression<Func<TEntity, bool>> predicate,
        bool includeInactive = false,
        CancellationToken ct = default);

    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, bool includeInactive = false, CancellationToken ct = default);

    Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, bool includeInactive = false, CancellationToken ct = default);

    /// <summary>A no-tracking query to build richer LINQ on (used inside entity repositories).</summary>
    IQueryable<TEntity> Query(bool includeInactive = false);

    /// <summary>
    /// One page for an admin list: every filter is applied (AND), then the order, newest first by default.
    /// Entity repositories can override <c>ListQuery</c> to include what the list shows (e.g. a category name).
    /// </summary>
    Task<(IReadOnlyList<TEntity> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        IEnumerable<Expression<Func<TEntity, bool>>>? filters = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        bool includeInactive = true,
        CancellationToken ct = default);

    // ---------- Post ----------
    /// <summary>Inserts a new row. Audit columns are filled automatically.</summary>
    Task<TEntity> PostAsync(TEntity entity, CancellationToken ct = default);

    Task PostRangeAsync(IEnumerable<TEntity> entities, CancellationToken ct = default);

    // ---------- Put ----------
    /// <summary>Replaces every column of an existing row with the values on <paramref name="entity"/>.</summary>
    Task<TEntity> PutAsync(TEntity entity, CancellationToken ct = default);

    // ---------- Patch ----------
    /// <summary>
    /// Loads the row, applies <paramref name="applyChanges"/> to it and saves.
    /// Only the columns whose values actually changed are written to the database.
    /// Returns null when the row does not exist.
    /// </summary>
    Task<TEntity?> PatchAsync(int id, Action<TEntity> applyChanges, CancellationToken ct = default);

    // ---------- Delete (soft) ----------
    /// <summary>Soft delete: sets IsActive = false. Nothing is ever removed from the database.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    /// <summary>Re-activates a soft-deleted row.</summary>
    Task<bool> RestoreAsync(int id, CancellationToken ct = default);
}
