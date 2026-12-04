using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Models.DTOs.Product;

/// <summary>Which products the admin list shows.</summary>
public enum ProductAdminFilter
{
    All,
    Published,
    Drafts,
    LowStock,
    SoldOut,
    Deactivated
}

public class ProductAdminQueryDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public ProductAdminFilter Filter { get; set; } = ProductAdminFilter.All;
}

/// <summary>One row of the admin product list.</summary>
public class ProductAdminRowDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public string? ImageUrl { get; set; }
    public int TotalStock { get; set; }
    public int VariantCount { get; set; }
    public bool HasLowStock { get; set; }
    public bool IsPublished { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>The main product form (name, prices, category, flags, search text).</summary>
public class ProductEditDto
{
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public int? BrandId { get; set; }
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsNewArrival { get; set; }
    public bool IsPublished { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    /// <summary>New products only: stock of the single default variant.</summary>
    public int InitialStock { get; set; }
}

/// <summary>Everything the product editor shows.</summary>
public class ProductAdminDetailDto : ProductEditDto, IAuditedDto
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<ProductImageAdminDto> Images { get; set; } = [];
    public List<ProductOptionAdminDto> Options { get; set; } = [];
    public List<ProductVariantAdminDto> Variants { get; set; } = [];

    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public class ProductImageAdminDto
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int SortOrder { get; set; }
    public bool IsPrimary { get; set; }
}

public class ProductOptionAdminDto
{
    public string Name { get; set; } = string.Empty;
    public List<ProductOptionValueAdminDto> Values { get; set; } = [];
}

public class ProductOptionValueAdminDto
{
    public string Value { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
}

public class ProductVariantAdminDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal? Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; }
    public int? ProductImageId { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>One row of the variants table as saved by the admin.</summary>
public class ProductVariantUpdateDto
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal? Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; }
    public int? ProductImageId { get; set; }
}

/// <summary>A photo's description and position, as edited under the photo.</summary>
public class ProductImageUpdateDto
{
    public int Id { get; set; }
    public string? AltText { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>A file the admin uploaded (the controller passes the stream through; the service saves it).</summary>
public class UploadedFileDto
{
    public Stream Content { get; set; } = Stream.Null;
    public string FileName { get; set; } = string.Empty;
    public long Length { get; set; }
}
