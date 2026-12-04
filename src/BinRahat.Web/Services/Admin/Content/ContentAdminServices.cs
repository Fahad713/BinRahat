using System.Linq.Expressions;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Blog;
using BinRahat.Web.Models.DTOs.ContentPage;
using BinRahat.Web.Models.DTOs.FaqItem;
using BinRahat.Web.Models.DTOs.HeroSlide;
using BinRahat.Web.Models.DTOs.Testimonial;
using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Content;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace BinRahat.Web.Services.Admin.Content;

/// <summary>Homepage slides. Changes show on the homepage straight away (the cache is cleared).</summary>
public class HeroSlideAdminService(IHeroSlideRepository slides, IMapper mapper, IMemoryCache cache)
    : CrudService<HeroSlide, HeroSlideAdminDto, HeroSlideEditDto>(slides, mapper), IHeroSlideAdminService
{
    protected override string EntityName => "Slide";

    protected override Expression<Func<HeroSlide, bool>> SearchFilter(string term) =>
        s => s.HeadingFilled.Contains(term) || s.HeadingOutlined.Contains(term) || s.Eyebrow.Contains(term);

    protected override Func<IQueryable<HeroSlide>, IOrderedQueryable<HeroSlide>> ListOrder => q => q.OrderBy(s => s.SortOrder).ThenBy(s => s.Id);

    protected override void Normalise(HeroSlideEditDto dto)
    {
        dto.Eyebrow = dto.Eyebrow?.Trim() ?? string.Empty;
        dto.HeadingFilled = dto.HeadingFilled?.Trim() ?? string.Empty;
        dto.HeadingOutlined = dto.HeadingOutlined?.Trim() ?? string.Empty;
        dto.ButtonText = string.IsNullOrWhiteSpace(dto.ButtonText) ? "Shop now" : dto.ButtonText.Trim();
        dto.ButtonUrl = string.IsNullOrWhiteSpace(dto.ButtonUrl) ? "/shop" : dto.ButtonUrl.Trim();
    }

    protected override Task<List<string>> ValidateAsync(HeroSlideEditDto dto, int? id, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.HeadingFilled)) errors.Add("Enter the first heading line.");
        if (string.IsNullOrWhiteSpace(dto.ImageUrl)) errors.Add("Add the slide image.");
        if (!dto.ButtonUrl.StartsWith('/') && !dto.ButtonUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            errors.Add("The button link should start with / (a page on this store) or https://.");
        return Task.FromResult(errors);
    }

    protected override Task AfterChangeAsync(CancellationToken ct)
    {
        cache.Remove(HomeContentService.HeroCacheKey);
        return Task.CompletedTask;
    }
}

public class TestimonialAdminService(ITestimonialRepository testimonials, IMapper mapper, IMemoryCache cache)
    : CrudService<Testimonial, TestimonialAdminDto, TestimonialEditDto>(testimonials, mapper), ITestimonialAdminService
{
    protected override string EntityName => "Testimonial";

    protected override Expression<Func<Testimonial, bool>> SearchFilter(string term) =>
        t => t.CustomerName.Contains(term) || t.Quote.Contains(term) || (t.Location != null && t.Location.Contains(term));

    protected override Func<IQueryable<Testimonial>, IOrderedQueryable<Testimonial>> ListOrder => q => q.OrderBy(t => t.SortOrder).ThenBy(t => t.Id);

    protected override void Normalise(TestimonialEditDto dto)
    {
        dto.CustomerName = dto.CustomerName?.Trim() ?? string.Empty;
        dto.Quote = dto.Quote?.Trim() ?? string.Empty;
        dto.Rating = Math.Clamp(dto.Rating, 1, 5);
    }

    protected override Task<List<string>> ValidateAsync(TestimonialEditDto dto, int? id, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.CustomerName)) errors.Add("Enter the customer's name.");
        if (string.IsNullOrWhiteSpace(dto.Quote)) errors.Add("Enter what the customer said.");
        return Task.FromResult(errors);
    }

    protected override Task AfterChangeAsync(CancellationToken ct)
    {
        cache.Remove(HomeContentService.TestimonialsCacheKey);
        return Task.CompletedTask;
    }
}

public class BlogCategoryAdminService(IBlogCategoryRepository categories, IMapper mapper)
    : CrudService<BlogCategory, BlogCategoryAdminDto, BlogCategoryEditDto>(categories, mapper), IBlogCategoryAdminService
{
    protected override string EntityName => "Blog category";

    protected override Expression<Func<BlogCategory, bool>> SearchFilter(string term) => c => c.Name.Contains(term);

    protected override Func<IQueryable<BlogCategory>, IOrderedQueryable<BlogCategory>> ListOrder => q => q.OrderBy(c => c.SortOrder).ThenBy(c => c.Name);

    protected override void Normalise(BlogCategoryEditDto dto)
    {
        dto.Name = dto.Name?.Trim() ?? string.Empty;
        dto.Slug = SlugHelper.Generate(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Name : dto.Slug);
    }

    protected override async Task<List<string>> ValidateAsync(BlogCategoryEditDto dto, int? id, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.Name)) errors.Add("Enter a name.");
        if (await categories.ExistsAsync(c => c.Slug == dto.Slug && c.Id != (id ?? 0), includeInactive: true, ct))
            errors.Add($"Another blog category already uses the link \"{dto.Slug}\".");
        return errors;
    }

    public async Task<IReadOnlyList<BlogCategoryAdminDto>> GetActiveAsync(CancellationToken ct = default) =>
        Mapper.Map<List<BlogCategoryAdminDto>>((await categories.GetAllAsync(ct: ct)).OrderBy(c => c.SortOrder).ThenBy(c => c.Name));
}

/// <summary>Blog posts. A post gets its publish date the first time it is published (unless one was typed).</summary>
public class BlogPostAdminService(IBlogPostRepository posts, IStorefrontContentService storefront, IMapper mapper, TimeProvider clock)
    : CrudService<BlogPost, BlogPostAdminDto, BlogPostEditDto>(posts, mapper), IBlogPostAdminService
{
    protected override string EntityName => "Post";

    protected override Expression<Func<BlogPost, bool>> SearchFilter(string term) =>
        p => p.Title.Contains(term) || (p.Excerpt != null && p.Excerpt.Contains(term));

    protected override void Normalise(BlogPostEditDto dto)
    {
        dto.Title = dto.Title?.Trim() ?? string.Empty;
        dto.Slug = SlugHelper.Generate(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Title : dto.Slug);
        dto.Content = dto.Content?.Trim() ?? string.Empty;
    }

    protected override async Task<List<string>> ValidateAsync(BlogPostEditDto dto, int? id, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.Title)) errors.Add("Enter a title.");
        if (dto.IsPublished && string.IsNullOrWhiteSpace(dto.Content)) errors.Add("Write the post before publishing it.");
        if (await posts.ExistsAsync(p => p.Slug == dto.Slug && p.Id != (id ?? 0), includeInactive: true, ct))
            errors.Add($"Another post already uses the link \"{dto.Slug}\".");
        return errors;
    }

    protected override void BeforeSave(BlogPost entity, bool isNew)
    {
        if (entity.IsPublished && entity.PublishedAt is null) entity.PublishedAt = clock.GetUtcNow().UtcDateTime;
    }

    protected override Task AfterChangeAsync(CancellationToken ct)
    {
        storefront.ClearCache();
        return Task.CompletedTask;
    }
}

public class ContentPageAdminService(IContentPageRepository pages, IStorefrontContentService storefront, IMapper mapper)
    : CrudService<ContentPage, ContentPageAdminDto, ContentPageEditDto>(pages, mapper), IContentPageAdminService
{
    protected override string EntityName => "Page";

    protected override Expression<Func<ContentPage, bool>> SearchFilter(string term) => p => p.Title.Contains(term) || p.Slug.Contains(term);

    protected override Func<IQueryable<ContentPage>, IOrderedQueryable<ContentPage>> ListOrder => q => q.OrderBy(p => p.PageType).ThenBy(p => p.Title);

    protected override void Normalise(ContentPageEditDto dto)
    {
        dto.Title = dto.Title?.Trim() ?? string.Empty;
        dto.Slug = SlugHelper.Generate(string.IsNullOrWhiteSpace(dto.Slug) ? dto.Title : dto.Slug);
    }

    protected override async Task<List<string>> ValidateAsync(ContentPageEditDto dto, int? id, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.Title)) errors.Add("Enter a title.");
        if (string.IsNullOrWhiteSpace(dto.Content)) errors.Add("Write the page text.");
        if (await pages.ExistsAsync(p => p.Slug == dto.Slug && p.Id != (id ?? 0), includeInactive: true, ct))
            errors.Add($"Another page already uses the link \"{dto.Slug}\".");
        return errors;
    }

    protected override Task AfterChangeAsync(CancellationToken ct)
    {
        storefront.ClearCache();
        return Task.CompletedTask;
    }
}

public class FaqItemAdminService(IFaqItemRepository faqs, IStorefrontContentService storefront, IMapper mapper)
    : CrudService<FaqItem, FaqItemAdminDto, FaqItemEditDto>(faqs, mapper), IFaqItemAdminService
{
    protected override string EntityName => "Question";

    protected override Expression<Func<FaqItem, bool>> SearchFilter(string term) =>
        f => f.Question.Contains(term) || f.Answer.Contains(term) || f.GroupName.Contains(term);

    protected override Func<IQueryable<FaqItem>, IOrderedQueryable<FaqItem>> ListOrder => q => q.OrderBy(f => f.GroupName).ThenBy(f => f.SortOrder);

    protected override void Normalise(FaqItemEditDto dto)
    {
        dto.GroupName = string.IsNullOrWhiteSpace(dto.GroupName) ? "General" : dto.GroupName.Trim();
        dto.Question = dto.Question?.Trim() ?? string.Empty;
        dto.Answer = dto.Answer?.Trim() ?? string.Empty;
    }

    protected override Task<List<string>> ValidateAsync(FaqItemEditDto dto, int? id, CancellationToken ct)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.Question)) errors.Add("Enter the question.");
        if (string.IsNullOrWhiteSpace(dto.Answer)) errors.Add("Enter the answer.");
        return Task.FromResult(errors);
    }

    protected override Task AfterChangeAsync(CancellationToken ct)
    {
        storefront.ClearCache();
        return Task.CompletedTask;
    }
}
