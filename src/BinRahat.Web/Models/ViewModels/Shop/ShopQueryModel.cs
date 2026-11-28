using System.Globalization;
using Microsoft.AspNetCore.Http;

namespace BinRahat.Web.Models.ViewModels.Shop;

/// <summary>
/// The shop query string (?category=..&amp;size=M&amp;sort=price-asc&amp;page=2), bound from the URL and
/// turned back into links (pagination, removable filter chips) by <see cref="ToUrl"/>.
/// Property names are the query-string keys.
/// </summary>
public class ShopQueryModel
{
    public const string DefaultSort = "featured";

    public List<string> Category { get; set; } = [];
    public List<string> Brand { get; set; } = [];
    public List<string> Size { get; set; } = [];
    public List<string> Colour { get; set; } = [];
    public decimal? Min { get; set; }
    public decimal? Max { get; set; }
    /// <summary>"in", "out" (both or neither = everything).</summary>
    public List<string> Stock { get; set; } = [];
    /// <summary>"1" = only products on sale.</summary>
    public string? Sale { get; set; }
    /// <summary>"1" = only new arrivals.</summary>
    public string? New { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;

    public bool IsOnSale() => Sale == "1";
    public bool IsNew() => New == "1";

    /// <summary>True when any filter is set (sort and page do not count).</summary>
    public bool HasFilters() =>
        Category.Count + Brand.Count + Size.Count + Colour.Count + Stock.Count > 0
        || Min is not null || Max is not null || IsOnSale() || IsNew();

    public bool HasCustomSort() => !string.IsNullOrEmpty(Sort) && Sort != DefaultSort;

    public bool Has(List<string> values, string value) => values.Contains(value, StringComparer.OrdinalIgnoreCase);

    /// <summary>A copy to change for one link (lists are copied too).</summary>
    public ShopQueryModel Copy()
    {
        var copy = (ShopQueryModel)MemberwiseClone();
        copy.Category = [.. Category];
        copy.Brand = [.. Brand];
        copy.Size = [.. Size];
        copy.Colour = [.. Colour];
        copy.Stock = [.. Stock];
        return copy;
    }

    /// <summary>The link for these filters on <paramref name="basePath"/>, e.g. "/shop/watches?colour=Black&amp;page=2".</summary>
    public string ToUrl(string basePath, int? page = null)
    {
        var pairs = new List<KeyValuePair<string, string?>>();
        void AddAll(string key, IEnumerable<string> values) => pairs.AddRange(values.Select(v => new KeyValuePair<string, string?>(key, v)));

        AddAll("category", Category);
        AddAll("brand", Brand);
        AddAll("size", Size);
        AddAll("colour", Colour);
        if (Min is decimal min) pairs.Add(new("min", min.ToString("0.##", CultureInfo.InvariantCulture)));
        if (Max is decimal max) pairs.Add(new("max", max.ToString("0.##", CultureInfo.InvariantCulture)));
        AddAll("stock", Stock);
        if (IsOnSale()) pairs.Add(new("sale", "1"));
        if (IsNew()) pairs.Add(new("new", "1"));
        if (HasCustomSort()) pairs.Add(new("sort", Sort));
        var p = page ?? 1;
        if (p > 1) pairs.Add(new("page", p.ToString(CultureInfo.InvariantCulture)));

        return pairs.Count == 0 ? basePath : basePath + QueryString.Create(pairs).ToUriComponent();
    }
}
