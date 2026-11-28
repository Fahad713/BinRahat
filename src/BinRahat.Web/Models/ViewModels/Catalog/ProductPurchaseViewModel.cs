namespace BinRahat.Web.Models.ViewModels.Catalog;

/// <summary>
/// The "buy" block: price, options, stock, quantity, add to cart and wishlist.
/// Shared by the quick view and the product page (Views/Shared/Catalog/_PurchasePanel.cshtml),
/// driven by the variant picker in wwwroot/js/catalog.js.
/// </summary>
public class ProductPurchaseViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string? ShortDescription { get; set; }
    public decimal Price { get; set; }
    public string PriceText { get; set; } = string.Empty;
    public string? CompareAtPriceText { get; set; }
    public int DiscountPercent { get; set; }
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public bool InStock { get; set; }
    public bool IsWishlisted { get; set; }
    public List<ProductImageViewModel> Images { get; set; } = [];
    public List<ProductOptionViewModel> Options { get; set; } = [];

    /// <summary>The variants as JSON for the picker: id, sku, title, price, was, stock, low, image, values.</summary>
    public string VariantsJson { get; set; } = "[]";
    public int? DefaultVariantId { get; set; }
}

public class ProductImageViewModel
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Alt { get; set; } = string.Empty;
}

public class ProductOptionViewModel
{
    public string Name { get; set; } = string.Empty;
    /// <summary>Colour options show round swatches; everything else shows size buttons.</summary>
    public bool IsColour { get; set; }
    public List<ProductOptionValueViewModel> Values { get; set; } = [];
}

public class ProductOptionValueViewModel
{
    public int Id { get; set; }
    public string Value { get; set; } = string.Empty;
    public string? Hex { get; set; }
}
