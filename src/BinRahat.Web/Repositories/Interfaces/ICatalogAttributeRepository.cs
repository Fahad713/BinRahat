using BinRahat.Web.Models.Entities.Catalog;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="CatalogAttribute"/> and its values.</summary>
public interface ICatalogAttributeRepository : IGenericRepository<CatalogAttribute>
{
    /// <summary>The attribute with its active values in sort order.</summary>
    Task<CatalogAttribute?> GetWithValuesAsync(int id, CancellationToken ct = default);

    /// <summary>Active attributes with their active values, in sort order.</summary>
    Task<IReadOnlyList<CatalogAttribute>> GetActiveWithValuesAsync(CancellationToken ct = default);

    /// <summary>Makes the attribute's values exactly this list: new ones added, missing ones deactivated, order kept.</summary>
    Task ReplaceValuesAsync(int attributeId, IReadOnlyList<(string Value, string? ColorHex)> values, CancellationToken ct = default);
}
