using System.Text.Json;
using System.Text.Json.Serialization;

namespace BinRahat.Web.Models.ViewModels.Product;

/// <summary>
/// schema.org JSON-LD for the product page (Product with offers, rating and reviews, plus BreadcrumbList).
/// Built from the page ViewModel only; the view passes the site origin so every URL is absolute.
/// System.Text.Json escapes &lt; and &gt;, so the output is safe inside a &lt;script&gt; tag.
/// </summary>
public static class ProductStructuredData
{
    private static readonly JsonSerializerOptions Json = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string Product(ProductPageViewModel page, string origin)
    {
        var url = origin + page.Url;
        var offers = page.Offers.Count > 0
            ? page.Offers.Select(o => Offer(o.Sku, o.Price, o.InStock, url)).ToList()
            : [Offer(page.Sku, page.Purchase.Price, page.Purchase.InStock, url)];

        var data = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "Product",
            ["name"] = page.Name,
            ["image"] = page.Purchase.Images.Select(i => Absolute(origin, i.Url)).ToList(),
            ["description"] = page.MetaDescription,
            ["sku"] = page.Sku,
            ["url"] = url,
            ["category"] = page.CategoryName,
            ["brand"] = page.BrandName is null ? null : new Dictionary<string, object> { ["@type"] = "Brand", ["name"] = page.BrandName },
            ["offers"] = offers
        };

        if (page.Reviews.TotalCount > 0)
        {
            data["aggregateRating"] = new Dictionary<string, object>
            {
                ["@type"] = "AggregateRating",
                ["ratingValue"] = page.Reviews.AverageRating,
                ["reviewCount"] = page.Reviews.TotalCount,
                ["bestRating"] = 5,
                ["worstRating"] = 1
            };
            data["review"] = page.Reviews.Items.Take(5).Select(r => new Dictionary<string, object?>
            {
                ["@type"] = "Review",
                ["author"] = new Dictionary<string, object> { ["@type"] = "Person", ["name"] = r.ReviewerName },
                ["datePublished"] = r.DateIso,
                ["name"] = r.Title,
                ["reviewBody"] = r.Body,
                ["reviewRating"] = new Dictionary<string, object> { ["@type"] = "Rating", ["ratingValue"] = r.Rating, ["bestRating"] = 5 }
            }).ToList();
        }

        return JsonSerializer.Serialize(data, Json);
    }

    public static string Breadcrumbs(ProductPageViewModel page, string origin)
    {
        var data = new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "BreadcrumbList",
            ["itemListElement"] = page.Breadcrumbs.Select((c, i) => new Dictionary<string, object>
            {
                ["@type"] = "ListItem",
                ["position"] = i + 1,
                ["name"] = c.Name,
                ["item"] = origin + (c.Url ?? page.Url)
            }).ToList()
        };
        return JsonSerializer.Serialize(data, Json);
    }

    private static Dictionary<string, object> Offer(string sku, decimal price, bool inStock, string url) => new()
    {
        ["@type"] = "Offer",
        ["sku"] = sku,
        ["price"] = Math.Round(price, 0),
        ["priceCurrency"] = "PKR",
        ["availability"] = inStock ? "https://schema.org/InStock" : "https://schema.org/OutOfStock",
        ["itemCondition"] = "https://schema.org/NewCondition",
        ["url"] = url
    };

    private static string Absolute(string origin, string url) => url.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? url : origin + url;
}
