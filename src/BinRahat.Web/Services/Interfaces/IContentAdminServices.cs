using BinRahat.Web.Models.DTOs.Blog;
using BinRahat.Web.Models.DTOs.Brand;
using BinRahat.Web.Models.DTOs.CatalogAttribute;
using BinRahat.Web.Models.DTOs.ContentPage;
using BinRahat.Web.Models.DTOs.DiscountCode;
using BinRahat.Web.Models.DTOs.FaqItem;
using BinRahat.Web.Models.DTOs.HeroSlide;
using BinRahat.Web.Models.DTOs.Testimonial;

namespace BinRahat.Web.Services.Interfaces;

// The simple admin tables. Each has its own rules in its implementation (Services/Admin).

/// <summary>Brands: unique link, homepage brand strip.</summary>
public interface IBrandAdminService : ICrudService<BrandAdminDto, BrandEditDto>
{
    /// <summary>Active brands for dropdowns, by name.</summary>
    Task<IReadOnlyList<BrandAdminDto>> GetActiveAsync(CancellationToken ct = default);
}

/// <summary>Option presets (Size, Colour…) offered in the product editor.</summary>
public interface ICatalogAttributeAdminService : ICrudService<CatalogAttributeDto, CatalogAttributeEditDto>
{
    /// <summary>Active presets with their values, in sort order.</summary>
    Task<IReadOnlyList<CatalogAttributeDto>> GetActiveAsync(CancellationToken ct = default);
}

/// <summary>Homepage hero slides.</summary>
public interface IHeroSlideAdminService : ICrudService<HeroSlideAdminDto, HeroSlideEditDto>;

/// <summary>Homepage testimonials.</summary>
public interface ITestimonialAdminService : ICrudService<TestimonialAdminDto, TestimonialEditDto>;

public interface IBlogCategoryAdminService : ICrudService<BlogCategoryAdminDto, BlogCategoryEditDto>
{
    Task<IReadOnlyList<BlogCategoryAdminDto>> GetActiveAsync(CancellationToken ct = default);
}

/// <summary>Blog posts: unique link, publish date set on first publish.</summary>
public interface IBlogPostAdminService : ICrudService<BlogPostAdminDto, BlogPostEditDto>;

/// <summary>About, Shipping, Returns, Privacy, Terms and other pages.</summary>
public interface IContentPageAdminService : ICrudService<ContentPageAdminDto, ContentPageEditDto>;

public interface IFaqItemAdminService : ICrudService<FaqItemAdminDto, FaqItemEditDto>;

/// <summary>Discount codes: unique code, sensible amounts and dates.</summary>
public interface IDiscountCodeAdminService : ICrudService<DiscountCodeAdminDto, DiscountCodeEditDto>;
