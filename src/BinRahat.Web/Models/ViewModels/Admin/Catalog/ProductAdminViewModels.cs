using System.ComponentModel.DataAnnotations;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.ViewModels.Admin.Common;
using BinRahat.Web.Models.ViewModels.Shop;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BinRahat.Web.Models.ViewModels.Admin.Catalog;

// ---------- List ----------

/// <summary>Query string of /admin/products: ?q=&amp;category=3&amp;filter=LowStock&amp;page=2.</summary>
public class ProductListQueryViewModel
{
    public int Page { get; set; } = 1;
    public string? Q { get; set; }
    public int? Category { get; set; }
    public ProductAdminFilter Filter { get; set; } = ProductAdminFilter.All;
}

public class ProductListViewModel
{
    public List<ProductRowViewModel> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int FirstItem { get; set; }
    public int LastItem { get; set; }
    public int TotalPages { get; set; }
    public int Page { get; set; }

    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public ProductAdminFilter Filter { get; set; }
    public List<AdminFilterChipViewModel> Filters { get; set; } = [];
    public List<SelectListItem> CategoryOptions { get; set; } = [];
    public PagerViewModel Pager { get; set; } = new();
}

public class ProductRowViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string? ImageUrl { get; set; }
    public string PriceText { get; set; } = string.Empty;
    public string? WasText { get; set; }
    public string StockText { get; set; } = string.Empty;
    /// <summary>ok, warn or err.</summary>
    public string StockTone { get; set; } = string.Empty;
    public int VariantCount { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string StatusTone { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; }
}

// ---------- The product form (drawn by EditorTemplates/Object) ----------

public class ProductFormViewModel
{
    [Required(ErrorMessage = "Enter the product name.")]
    [StringLength(200)]
    [UIHint("Wide")]
    [Display(Name = "Name", Order = 1)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a SKU (your stock code).")]
    [StringLength(64)]
    [Display(Name = "SKU", Order = 2, Prompt = "BR-SHIRT-001", Description = "Your own stock code. Variant SKUs start with it.")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a category.")]
    [UIHint("Select")]
    [Display(Name = "Category", Order = 3, Prompt = "Choose a category")]
    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "Enter the price.")]
    [Range(1, 100000000, ErrorMessage = "Enter a price above 0.")]
    [Display(Name = "Price (Rs)", Order = 4)]
    public decimal Price { get; set; }

    [Range(1, 100000000)]
    [Display(Name = "Was price (Rs)", Order = 5, Description = "Fill in to show the product on sale, e.g. was Rs 9,000, now Rs 7,500.")]
    public decimal? CompareAtPrice { get; set; }

    [UIHint("Select")]
    [Display(Name = "Brand", Order = 6)]
    public int? BrandId { get; set; }

    [DataType(DataType.MultilineText)]
    [StringLength(500)]
    [Display(Name = "Short description", Order = 7, Description = "One or two lines shown beside the photos.")]
    public string? ShortDescription { get; set; }

    [UIHint("Html")]
    [Display(Name = "Full description", Order = 8, Description = "Materials, fit, care. Shown under the photos.")]
    public string? Description { get; set; }

    [Display(Name = "Published (customers can see and buy it)", Order = 10, GroupName = "Where it shows")]
    public bool IsPublished { get; set; }

    [Display(Name = "Featured on the homepage", Order = 11, GroupName = "Where it shows")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Marked as a new arrival", Order = 12, GroupName = "Where it shows")]
    public bool IsNewArrival { get; set; }

    [StringLength(220)]
    [Display(Name = "Link name", Order = 20, GroupName = "Search engines", Description = "The page opens at /products/{link name}. Leave empty to make it from the name.")]
    public string? Slug { get; set; }

    [StringLength(160)]
    [Display(Name = "Search title", Order = 21, GroupName = "Search engines", Description = "Leave empty to use the name.")]
    public string? MetaTitle { get; set; }

    [DataType(DataType.MultilineText)]
    [StringLength(320)]
    [Display(Name = "Search description", Order = 22, GroupName = "Search engines")]
    public string? MetaDescription { get; set; }
}

/// <summary>Adding a product: the same form plus its starting stock.</summary>
public class ProductCreateViewModel : ProductFormViewModel
{
    [Range(0, 1000000, ErrorMessage = "Stock can't be negative.")]
    [Display(Name = "Stock", Order = 9, Description = "How many you have. If it comes in sizes or colours, add those on the next page.")]
    public int InitialStock { get; set; }
}

// ---------- The product editor page ----------

public class ProductEditorViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsPublished { get; set; }
    public string ViewUrl { get; set; } = string.Empty;
    public string AuditText { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string ReviewText { get; set; } = string.Empty;
    public string TotalStockText { get; set; } = string.Empty;

    public ProductFormViewModel Form { get; set; } = new();

    public List<ProductImageViewModel> Images { get; set; } = [];

    public string OptionsText { get; set; } = string.Empty;
    public List<OptionPresetViewModel> Presets { get; set; } = [];
    public bool HasOptions { get; set; }

    public List<VariantFormViewModel> Variants { get; set; } = [];
    public int InactiveVariantCount { get; set; }
    public List<SelectListItem> ImageOptions { get; set; } = [];
}

public class ProductImageViewModel
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int SortOrder { get; set; }
    public bool IsPrimary { get; set; }
}

/// <summary>A ready-made option line from Attributes, e.g. "Size: S, M, L".</summary>
public class OptionPresetViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Line { get; set; } = string.Empty;
}

/// <summary>One row of the variants table (posted back as Variants[i].*).</summary>
public class VariantFormViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a SKU.")]
    [StringLength(64)]
    public string Sku { get; set; } = string.Empty;

    [Range(1, 100000000)]
    public decimal? Price { get; set; }

    [Range(1, 100000000)]
    public decimal? CompareAtPrice { get; set; }

    [Range(0, 1000000)]
    public int StockQuantity { get; set; }

    [Range(0, 100000)]
    public int LowStockThreshold { get; set; }

    public int? ProductImageId { get; set; }
    public bool IsDefault { get; set; }
}

/// <summary>A photo's description and position (posted back as Images[i].*).</summary>
public class ImageFormViewModel
{
    public int Id { get; set; }
    [StringLength(200)]
    public string? AltText { get; set; }
    [Range(0, 999)]
    public int SortOrder { get; set; }
}
