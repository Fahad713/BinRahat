using AutoMapper;
using BinRahat.Web.Models.DTOs.Blog;
using BinRahat.Web.Models.DTOs.Brand;
using BinRahat.Web.Models.DTOs.CatalogAttribute;
using BinRahat.Web.Models.DTOs.ContentPage;
using BinRahat.Web.Models.DTOs.DiscountCode;
using BinRahat.Web.Models.DTOs.FaqItem;
using BinRahat.Web.Models.DTOs.HeroSlide;
using BinRahat.Web.Models.DTOs.Testimonial;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.ViewModels.Admin.Catalog;
using BinRahat.Web.Models.ViewModels.Admin.Content;
using BinRahat.Web.Models.ViewModels.Admin.Marketing;
using BinRahat.Web.Services.Catalog;
using BinRahat.Web.Services.Common;

namespace BinRahat.Web.Mapping;

/// <summary>
/// Admin maps for the simple tables: entity → DTO → form/row view models, and form → edit DTO → entity.
/// Dates on forms are Pakistan time; DTOs and entities hold UTC.
/// </summary>
public class AdminContentProfile : Profile
{
    public AdminContentProfile()
    {
        // ---------- Brands ----------
        CreateMap<Brand, BrandAdminDto>();
        CreateMap<BrandEditDto, Brand>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.Slug, o => o.MapFrom(s => s.Slug ?? string.Empty))
            .ForMember(d => d.Products, o => o.Ignore());
        CreateMap<BrandAdminDto, BrandFormViewModel>();
        CreateMap<BrandFormViewModel, BrandEditDto>();
        CreateMap<BrandAdminDto, BrandRowViewModel>();

        // ---------- Attributes (option presets) ----------
        CreateMap<CatalogAttributeValue, CatalogAttributeValueDto>();
        CreateMap<CatalogAttribute, CatalogAttributeDto>()
            .ForMember(d => d.Values, o => o.MapFrom(s => s.Values.Where(v => v.IsActive).OrderBy(v => v.SortOrder)));
        CreateMap<CatalogAttributeEditDto, CatalogAttribute>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.Values, o => o.Ignore());
        CreateMap<CatalogAttributeDto, AttributeFormViewModel>()
            .ForMember(d => d.ValuesText, o => o.MapFrom(s =>
                OptionTextParser.FormatValues(s.Values.Select(v => new OptionTextParser.ParsedValue(v.Value, v.ColorHex)))));
        CreateMap<AttributeFormViewModel, CatalogAttributeEditDto>();
        CreateMap<CatalogAttributeValueDto, AttributeValueChipViewModel>();
        CreateMap<CatalogAttributeDto, AttributeRowViewModel>();

        // ---------- Homepage slides ----------
        CreateMap<HeroSlide, HeroSlideAdminDto>();
        CreateMap<HeroSlideEditDto, HeroSlide>().IgnoreBaseEntityMembers();
        CreateMap<HeroSlideAdminDto, SlideFormViewModel>();
        CreateMap<SlideFormViewModel, HeroSlideEditDto>();
        CreateMap<HeroSlideAdminDto, SlideRowViewModel>()
            .ForMember(d => d.Heading, o => o.MapFrom(s => (s.HeadingFilled + " " + s.HeadingOutlined).Trim()));

        // ---------- Testimonials ----------
        CreateMap<Testimonial, TestimonialAdminDto>();
        CreateMap<TestimonialEditDto, Testimonial>().IgnoreBaseEntityMembers();
        CreateMap<TestimonialAdminDto, TestimonialFormViewModel>();
        CreateMap<TestimonialFormViewModel, TestimonialEditDto>();
        CreateMap<TestimonialAdminDto, TestimonialRowViewModel>()
            .ForMember(d => d.Stars, o => o.MapFrom(s => new string('★', Math.Clamp(s.Rating, 0, 5)) + new string('☆', 5 - Math.Clamp(s.Rating, 0, 5))));

        // ---------- Blog ----------
        CreateMap<BlogCategory, BlogCategoryAdminDto>();
        CreateMap<BlogCategoryEditDto, BlogCategory>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.Slug, o => o.MapFrom(s => s.Slug ?? string.Empty))
            .ForMember(d => d.Posts, o => o.Ignore());
        CreateMap<BlogCategoryAdminDto, BlogCategoryFormViewModel>();
        CreateMap<BlogCategoryFormViewModel, BlogCategoryEditDto>();
        CreateMap<BlogCategoryAdminDto, BlogCategoryRowViewModel>();

        CreateMap<BlogPost, BlogPostAdminDto>()
            .ForMember(d => d.BlogCategoryName, o => o.MapFrom(s => s.BlogCategory != null ? s.BlogCategory.Name : null));
        CreateMap<BlogPostEditDto, BlogPost>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.Slug, o => o.MapFrom(s => s.Slug ?? string.Empty))
            .ForMember(d => d.BlogCategory, o => o.Ignore());
        CreateMap<BlogPostAdminDto, BlogPostFormViewModel>()
            .ForMember(d => d.PublishedAt, o => o.MapFrom(s => s.PublishedAt.HasValue ? DateDisplay.ToPakistan(s.PublishedAt.Value) : (DateTime?)null));
        CreateMap<BlogPostFormViewModel, BlogPostEditDto>()
            .ForMember(d => d.PublishedAt, o => o.MapFrom(s => s.PublishedAt.HasValue ? DateDisplay.FromPakistan(s.PublishedAt.Value) : (DateTime?)null));
        CreateMap<BlogPostAdminDto, BlogPostRowViewModel>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.BlogCategoryName))
            .ForMember(d => d.PublishedText, o => o.MapFrom(s => DateDisplay.Date(s.PublishedAt)));

        // ---------- Pages ----------
        CreateMap<ContentPage, ContentPageAdminDto>();
        CreateMap<ContentPageEditDto, ContentPage>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.Slug, o => o.MapFrom(s => s.Slug ?? string.Empty));
        CreateMap<ContentPageAdminDto, PageFormViewModel>();
        CreateMap<PageFormViewModel, ContentPageEditDto>();
        CreateMap<ContentPageAdminDto, PageRowViewModel>()
            .ForMember(d => d.Slug, o => o.MapFrom(s => s.Slug ?? string.Empty))
            .ForMember(d => d.PageTypeText, o => o.MapFrom(s => s.PageType == ContentPageType.Policy ? "Policy" : "Page"))
            .ForMember(d => d.UpdatedText, o => o.MapFrom(s => DateDisplay.Date(s.UpdatedAt ?? s.CreatedAt)));

        // ---------- FAQ ----------
        CreateMap<FaqItem, FaqItemAdminDto>();
        CreateMap<FaqItemEditDto, FaqItem>().IgnoreBaseEntityMembers();
        CreateMap<FaqItemAdminDto, FaqFormViewModel>();
        CreateMap<FaqFormViewModel, FaqItemEditDto>();
        CreateMap<FaqItemAdminDto, FaqRowViewModel>();

        // ---------- Discount codes ----------
        CreateMap<DiscountCode, DiscountCodeAdminDto>();
        CreateMap<DiscountCodeEditDto, DiscountCode>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.UsedCount, o => o.Ignore());
        CreateMap<DiscountCodeAdminDto, DiscountFormViewModel>()
            .ForMember(d => d.StartsAt, o => o.MapFrom(s => s.StartsAt.HasValue ? DateDisplay.ToPakistan(s.StartsAt.Value) : (DateTime?)null))
            .ForMember(d => d.EndsAt, o => o.MapFrom(s => s.EndsAt.HasValue ? DateDisplay.ToPakistan(s.EndsAt.Value) : (DateTime?)null));
        CreateMap<DiscountFormViewModel, DiscountCodeEditDto>()
            .ForMember(d => d.StartsAt, o => o.MapFrom(s => s.StartsAt.HasValue ? DateDisplay.FromPakistan(s.StartsAt.Value) : (DateTime?)null))
            .ForMember(d => d.EndsAt, o => o.MapFrom(s => s.EndsAt.HasValue ? DateDisplay.FromPakistan(s.EndsAt.Value) : (DateTime?)null));
        CreateMap<DiscountCodeAdminDto, DiscountRowViewModel>()
            .ForMember(d => d.ValueText, o => o.MapFrom(s => DiscountValueText(s)))
            .ForMember(d => d.UsageText, o => o.MapFrom(s => s.UsageLimit.HasValue ? $"{s.UsedCount} of {s.UsageLimit}" : $"{s.UsedCount} used"))
            .ForMember(d => d.DatesText, o => o.MapFrom(s => DiscountDatesText(s)))
            .ForMember(d => d.StateText, o => o.MapFrom(s => DiscountState(s).Text))
            .ForMember(d => d.StateTone, o => o.MapFrom(s => DiscountState(s).Tone));
    }

    private static string DiscountValueText(DiscountCodeAdminDto s)
    {
        var text = s.Type == DiscountType.Percentage ? $"{s.Value:0.##}% off" : $"{MoneyFormatter.Format(s.Value)} off";
        if (s.MinimumOrderAmount is decimal min && min > 0) text += $" over {MoneyFormatter.Format(min)}";
        return text;
    }

    private static string DiscountDatesText(DiscountCodeAdminDto s) => (s.StartsAt, s.EndsAt) switch
    {
        (null, null) => "No end date",
        (DateTime from, null) => $"From {DateDisplay.Date(from)}",
        (null, DateTime to) => $"Until {DateDisplay.Date(to)}",
        (DateTime from, DateTime to) => $"{DateDisplay.Date(from)} to {DateDisplay.Date(to)}"
    };

    private static (string Text, string Tone) DiscountState(DiscountCodeAdminDto s)
    {
        var now = DateTime.UtcNow;
        if (!s.IsActive) return ("Deactivated", "mute");
        if (s.EndsAt is DateTime end && end < now) return ("Expired", "err");
        if (s.UsageLimit is int limit && s.UsedCount >= limit) return ("Used up", "err");
        if (s.StartsAt is DateTime start && start > now) return ("Scheduled", "info");
        return ("Live", "ok");
    }
}
