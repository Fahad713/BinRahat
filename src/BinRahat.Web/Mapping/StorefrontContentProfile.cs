using System.Globalization;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Content;
using BinRahat.Web.Models.DTOs.StoreSetting;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.ViewModels.Content;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Seo;

namespace BinRahat.Web.Mapping;

/// <summary>Storefront pages, FAQ, journal and contact: entities → DTOs → view models (text becomes safe HTML here).</summary>
public class StorefrontContentProfile : Profile
{
    public StorefrontContentProfile()
    {
        // ---------- Entity → DTO ----------
        CreateMap<ContentPage, ContentPageDto>();
        CreateMap<ContentPage, ContentPageLinkDto>();
        CreateMap<FaqItem, FaqEntryDto>();
        CreateMap<BlogCategory, BlogCategoryLinkDto>().ForMember(d => d.PostCount, o => o.Ignore());
        CreateMap<BlogPost, BlogPostSummaryDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.BlogCategory != null && s.BlogCategory.IsActive ? s.BlogCategory.Name : null))
            .ForMember(d => d.CategorySlug, o => o.MapFrom(s => s.BlogCategory != null && s.BlogCategory.IsActive ? s.BlogCategory.Slug : null))
            .ForMember(d => d.PublishedAt, o => o.MapFrom(s => s.PublishedAt ?? s.CreatedAt));
        CreateMap<BlogPost, BlogPostDto>().IncludeBase<BlogPost, BlogPostSummaryDto>();
        CreateMap<ContactMessageDto, ContactMessage>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.IsRead, o => o.Ignore());
        CreateMap<ContactMessage, ContactMessageAdminDto>();

        // ---------- DTO → view model ----------
        CreateMap<ContentPageDto, ContentPageViewModel>()
            .ForMember(d => d.Html, o => o.MapFrom(s => ContentHtml.Render(s.Content)))
            .ForMember(d => d.MetaDescription, o => o.MapFrom(s => s.MetaDescription ?? ContentHtml.PlainText(s.Content, 160)))
            .ForMember(d => d.Url, o => o.MapFrom(s => PageUrl(s.Slug)))
            .ForMember(d => d.UpdatedText, o => o.MapFrom(s => DateDisplay.Date(s.UpdatedAt ?? s.CreatedAt)))
            .ForMember(d => d.IsPolicy, o => o.MapFrom(s => s.PageType == ContentPageType.Policy))
            .ForMember(d => d.OtherPolicies, o => o.Ignore());
        CreateMap<ContentPageLinkDto, PageLinkViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => PageUrl(s.Slug)))
            .ForMember(d => d.IsCurrent, o => o.Ignore());

        CreateMap<FaqEntryDto, FaqItemViewModel>()
            .ForMember(d => d.AnswerHtml, o => o.MapFrom(s => ContentHtml.Render(s.Answer)))
            .ForMember(d => d.AnswerText, o => o.MapFrom(s => ContentHtml.PlainText(s.Answer, 2000)));
        CreateMap<FaqGroupDto, FaqGroupViewModel>()
            .ForMember(d => d.Anchor, o => o.MapFrom(s => SlugHelper.Generate(s.Name)));

        CreateMap<BlogPostSummaryDto, JournalCardViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => "/journal/" + s.Slug))
            .ForMember(d => d.ExcerptText, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.Excerpt) ? ContentHtml.PlainText(s.Content, 180) : s.Excerpt))
            .ForMember(d => d.CategoryUrl, o => o.MapFrom(s => s.CategorySlug == null ? null : "/journal/category/" + s.CategorySlug))
            .ForMember(d => d.DateText, o => o.MapFrom(s => DateDisplay.Date(s.PublishedAt)))
            .ForMember(d => d.DateIso, o => o.MapFrom(s => DateDisplay.ToPakistan(s.PublishedAt).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)))
            .ForMember(d => d.ReadingText, o => o.MapFrom(s => $"{ContentHtml.ReadingMinutes(s.Content)} min read"));
        CreateMap<BlogPostDto, JournalPostViewModel>()
            .IncludeBase<BlogPostSummaryDto, JournalCardViewModel>()
            .ForMember(d => d.Html, o => o.MapFrom(s => ContentHtml.Render(s.Content)))
            .ForMember(d => d.MetaDescription, o => o.MapFrom(s => s.MetaDescription ?? s.Excerpt ?? ContentHtml.PlainText(s.Content, 160)))
            .ForMember(d => d.UpdatedIso, o => o.MapFrom(s => (s.UpdatedAt ?? s.PublishedAt).ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)))
            .ForMember(d => d.MorePosts, o => o.Ignore());
        CreateMap<PagedResultDto<BlogPostSummaryDto>, JournalIndexViewModel>()
            .ForMember(d => d.Posts, o => o.MapFrom(s => s.Items))
            .ForMember(d => d.CategoryName, o => o.Ignore())
            .ForMember(d => d.Url, o => o.Ignore())
            .ForMember(d => d.Categories, o => o.Ignore())
            .ForMember(d => d.Pager, o => o.Ignore());
        CreateMap<BlogCategoryLinkDto, JournalCategoryLinkViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => "/journal/category/" + s.Slug))
            .ForMember(d => d.Count, o => o.MapFrom(s => s.PostCount))
            .ForMember(d => d.IsOn, o => o.Ignore());

        CreateMap<ContactFormViewModel, ContactMessageDto>();
        CreateMap<StoreInfoDto, ContactPageViewModel>()
            .ForMember(d => d.Form, o => o.Ignore())
            .ForMember(d => d.Sent, o => o.Ignore())
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.ContactPhone))
            .ForMember(d => d.PhoneHref, o => o.MapFrom(s => s.ContactPhone == null ? null : "tel:" + new string(s.ContactPhone.Where(c => char.IsDigit(c) || c == '+').ToArray())))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.ContactEmail))
            .ForMember(d => d.WhatsAppUrl, o => o.MapFrom(s => WhatsAppUrl(s.ContactWhatsApp)))
            .ForMember(d => d.City, o => o.MapFrom(s => s.ContactCity));
    }

    public static string PageUrl(string slug) => SitemapService.PageRoutes.TryGetValue(slug, out var route) ? route : "/pages/" + slug;

    private static string? WhatsAppUrl(string? number)
    {
        if (string.IsNullOrWhiteSpace(number)) return null;
        var digits = new string(number.Where(char.IsDigit).ToArray());
        if (digits.StartsWith('0')) digits = "92" + digits[1..];
        return $"https://wa.me/{digits}";
    }
}
