using AutoMapper;
using BinRahat.Web.Models.DTOs.Blog;
using BinRahat.Web.Models.DTOs.Brand;
using BinRahat.Web.Models.DTOs.CatalogAttribute;
using BinRahat.Web.Models.DTOs.ContentPage;
using BinRahat.Web.Models.DTOs.DiscountCode;
using BinRahat.Web.Models.DTOs.FaqItem;
using BinRahat.Web.Models.DTOs.HeroSlide;
using BinRahat.Web.Models.DTOs.Testimonial;
using BinRahat.Web.Models.ViewModels.Admin.Catalog;
using BinRahat.Web.Models.ViewModels.Admin.Content;
using BinRahat.Web.Models.ViewModels.Admin.Marketing;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BinRahat.Web.Areas.Admin.Controllers;

// The simple admin tables. All behaviour is in CrudControllerBase and each table's service;
// these classes only name the table, its route and any dropdowns.

[Authorize(Roles = AppRoles.Editors)]
[Route("admin/brands")]
public class BrandsController(IBrandAdminService service, IMapper mapper)
    : CrudControllerBase<BrandAdminDto, BrandEditDto, BrandRowViewModel, BrandFormViewModel>(service, mapper)
{
    protected override string Plural => "Brands";
    protected override string Singular => "Brand";
    protected override string BaseUrl => "/admin/brands";
    protected override string UploadFolder => "brands";
    protected override string? ListIntro => "Brands appear on products and in the shop filters. Tick \"homepage\" to show a brand in the brand strip.";
}

[Authorize(Roles = AppRoles.Editors)]
[Route("admin/attributes")]
public class AttributesController(ICatalogAttributeAdminService service, IMapper mapper)
    : CrudControllerBase<CatalogAttributeDto, CatalogAttributeEditDto, AttributeRowViewModel, AttributeFormViewModel>(service, mapper)
{
    protected override string Plural => "Attributes";
    protected override string Singular => "Attribute";
    protected override string BaseUrl => "/admin/attributes";
    protected override string? ListIntro => "Ready-made option lists such as sizes and colours. In the product editor one click adds them, so values are spelled the same on every product.";
}

[Authorize(Roles = AppRoles.Editors)]
[Route("admin/slides")]
public class SlidesController(IHeroSlideAdminService service, IMapper mapper)
    : CrudControllerBase<HeroSlideAdminDto, HeroSlideEditDto, SlideRowViewModel, SlideFormViewModel>(service, mapper)
{
    protected override string Plural => "Homepage slides";
    protected override string Singular => "Slide";
    protected override string BaseUrl => "/admin/slides";
    protected override string UploadFolder => "slides";
    protected override string? ListIntro => "The large pictures at the top of the homepage. They change every 6 seconds, in sort order.";
    protected override string? StorefrontUrl(HeroSlideAdminDto dto) => "/";
}

[Authorize(Roles = AppRoles.Editors)]
[Route("admin/testimonials")]
public class TestimonialsController(ITestimonialAdminService service, IMapper mapper)
    : CrudControllerBase<TestimonialAdminDto, TestimonialEditDto, TestimonialRowViewModel, TestimonialFormViewModel>(service, mapper)
{
    protected override string Plural => "Testimonials";
    protected override string Singular => "Testimonial";
    protected override string BaseUrl => "/admin/testimonials";
    protected override string UploadFolder => "testimonials";
    protected override string? ListIntro => "Customer quotes shown in the homepage carousel.";
}

[Authorize(Roles = AppRoles.Editors)]
[Route("admin/blog-categories")]
public class BlogCategoriesController(IBlogCategoryAdminService service, IMapper mapper)
    : CrudControllerBase<BlogCategoryAdminDto, BlogCategoryEditDto, BlogCategoryRowViewModel, BlogCategoryFormViewModel>(service, mapper)
{
    protected override string Plural => "Blog categories";
    protected override string Singular => "Blog category";
    protected override string BaseUrl => "/admin/blog-categories";
}

[Authorize(Roles = AppRoles.Editors)]
[Route("admin/blog")]
public class BlogController(IBlogPostAdminService service, IBlogCategoryAdminService categories, IMapper mapper)
    : CrudControllerBase<BlogPostAdminDto, BlogPostEditDto, BlogPostRowViewModel, BlogPostFormViewModel>(service, mapper)
{
    protected override string Plural => "Blog posts";
    protected override string Singular => "Post";
    protected override string BaseUrl => "/admin/blog";
    protected override string UploadFolder => "blog";
    protected override string SearchPlaceholder => "Search posts";
    protected override string? StorefrontUrl(BlogPostAdminDto dto) => dto.IsPublished ? $"/journal/{dto.Slug}" : null;

    protected override async Task PrepareFormAsync(BlogPostFormViewModel form, int? id, CancellationToken ct)
    {
        var list = await categories.GetActiveAsync(ct);
        ViewData[nameof(BlogPostFormViewModel.BlogCategoryId) + "Options"] =
            list.Select(c => new SelectListItem(c.Name, c.Id.ToString(), c.Id == form.BlogCategoryId)).ToList();
    }
}

[Authorize(Roles = AppRoles.Editors)]
[Route("admin/pages")]
public class PagesController(IContentPageAdminService service, IMapper mapper)
    : CrudControllerBase<ContentPageAdminDto, ContentPageEditDto, PageRowViewModel, PageFormViewModel>(service, mapper)
{
    protected override string Plural => "Pages";
    protected override string Singular => "Page";
    protected override string BaseUrl => "/admin/pages";
    protected override string? ListIntro => "About, delivery, returns, privacy, terms and any other page with its own link.";
    protected override string? StorefrontUrl(ContentPageAdminDto dto) => BinRahat.Web.Mapping.StorefrontContentProfile.PageUrl(dto.Slug ?? string.Empty);
}

[Authorize(Roles = AppRoles.Editors)]
[Route("admin/faq")]
public class FaqController(IFaqItemAdminService service, IMapper mapper)
    : CrudControllerBase<FaqItemAdminDto, FaqItemEditDto, FaqRowViewModel, FaqFormViewModel>(service, mapper)
{
    protected override string Plural => "Questions (FAQ)";
    protected override string Singular => "Question";
    protected override string BaseUrl => "/admin/faq";
    protected override string? ListIntro => "Questions and answers for the FAQ page, grouped by topic.";
}

[Authorize(Roles = AppRoles.Editors)]
[Route("admin/discounts")]
public class DiscountsController(IDiscountCodeAdminService service, IMapper mapper)
    : CrudControllerBase<DiscountCodeAdminDto, DiscountCodeEditDto, DiscountRowViewModel, DiscountFormViewModel>(service, mapper)
{
    protected override string Plural => "Discount codes";
    protected override string Singular => "Discount code";
    protected override string BaseUrl => "/admin/discounts";
    protected override string SearchPlaceholder => "Search codes";
    protected override string? ListIntro => "Codes customers type in the cart. Deactivating a code stops it working at once; orders that used it keep their discount.";
}
