using BinRahat.Web.Models.ViewModels.Catalog;

namespace BinRahat.Web.Models.ViewModels.Product;

/// <summary>The product page (/products/{slug}): gallery, buy block, details, reviews and related pieces.</summary>
public class ProductPageViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    /// <summary>"Brand · Category" above the name.</summary>
    public string Eyebrow { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    /// <summary>Rich text entered by the store admin (trusted HTML).</summary>
    public string? DescriptionHtml { get; set; }
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }

    /// <summary>The SKU of the variant picked when the page opens (the page script updates it).</summary>
    public string Sku { get; set; } = string.Empty;
    /// <summary>Only clothing with a Size option gets the size guide.</summary>
    public bool ShowSizeGuide { get; set; }

    public string PageTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;

    public ProductPurchaseViewModel Purchase { get; set; } = new();
    public List<BreadcrumbItemViewModel> Breadcrumbs { get; set; } = [];
    public List<SpecificationRowViewModel> Specifications { get; set; } = [];
    public List<ProductOfferViewModel> Offers { get; set; } = [];

    public ProductShippingViewModel Shipping { get; set; } = new();
    public ProductReviewsViewModel Reviews { get; set; } = new();
    public ProductReviewFormViewModel ReviewForm { get; set; } = new();
    /// <summary>True when the review form is shown again with errors.</summary>
    public bool ReviewFormOpen { get; set; }
    public List<ProductCardViewModel> Related { get; set; } = [];
}

public class BreadcrumbItemViewModel
{
    public string Name { get; set; } = string.Empty;
    /// <summary>Null for the current page (last crumb).</summary>
    public string? Url { get; set; }
}

public class SpecificationRowViewModel
{
    public string Label { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

/// <summary>One variant as a structured-data Offer.</summary>
public class ProductOfferViewModel
{
    public string Sku { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool InStock { get; set; }
}

/// <summary>Delivery lines from the store settings.</summary>
public class ProductShippingViewModel
{
    /// <summary>"Rs 250", or null when delivery is free / not set.</summary>
    public string? FlatFeeText { get; set; }
    /// <summary>"Rs 5,000", or null when there is no free-delivery threshold.</summary>
    public string? FreeAboveText { get; set; }
}

public class ProductReviewsViewModel
{
    public decimal AverageRating { get; set; }
    /// <summary>"4.8"</summary>
    public string AverageText { get; set; } = "0";
    public int TotalCount { get; set; }
    /// <summary>5 stars first, down to 1.</summary>
    public List<StarBarViewModel> Bars { get; set; } = [];
    public List<ReviewItemViewModel> Items { get; set; } = [];
}

public class StarBarViewModel
{
    public int Stars { get; set; }
    public int Count { get; set; }
    public int Percent { get; set; }
}

public class ReviewItemViewModel
{
    public string ReviewerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string Body { get; set; } = string.Empty;
    public bool IsVerifiedPurchase { get; set; }
    /// <summary>"12 Nov 2026"</summary>
    public string DateText { get; set; } = string.Empty;
    /// <summary>"2026-11-12" for &lt;time&gt; and structured data.</summary>
    public string DateIso { get; set; } = string.Empty;
}
