namespace BinRahat.Web.Models.DTOs.Product;

/// <summary>Everything the product page and quick view show.</summary>
public class ProductDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public bool IsNewArrival { get; set; }
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string? ParentCategoryName { get; set; }
    public string? ParentCategorySlug { get; set; }
    public string? BrandName { get; set; }
    public string? BrandSlug { get; set; }

    public List<ProductImageDto> Images { get; set; } = [];
    public List<ProductOptionDto> Options { get; set; } = [];
    public List<ProductVariantDto> Variants { get; set; } = [];

    public bool IsWishlisted { get; set; }
    public bool InStock => Variants.Any(v => v.StockQuantity > 0);
}

public class ProductImageDto
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
}

public class ProductOptionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<ProductOptionValueDto> Values { get; set; } = [];
}

public class ProductOptionValueDto
{
    public int Id { get; set; }
    public string Value { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
}

public class ProductVariantDto
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    /// <summary>The price to charge: the variant's own price, or the product price.</summary>
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; }
    public int? ProductImageId { get; set; }
    public bool IsDefault { get; set; }
    public List<int> OptionValueIds { get; set; } = [];
}
