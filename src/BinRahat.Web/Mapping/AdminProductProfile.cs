using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.ViewModels.Admin.Catalog;
using BinRahat.Web.Services.Catalog;
using BinRahat.Web.Services.Common;
using Microsoft.AspNetCore.Http;

namespace BinRahat.Web.Mapping;

/// <summary>Admin product editor maps: entity ↔ DTOs ↔ list rows, forms and the variants table.</summary>
public class AdminProductProfile : Profile
{
    public AdminProductProfile()
    {
        // ---------- Entity → DTO ----------
        CreateMap<Product, ProductAdminRowDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.BrandName, o => o.MapFrom(s => s.Brand != null ? s.Brand.Name : null))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.Images.Where(i => i.IsActive).OrderByDescending(i => i.IsPrimary).ThenBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault()))
            .ForMember(d => d.TotalStock, o => o.MapFrom(s => s.Variants.Where(v => v.IsActive).Sum(v => v.StockQuantity)))
            .ForMember(d => d.VariantCount, o => o.MapFrom(s => s.Variants.Count(v => v.IsActive)))
            .ForMember(d => d.HasLowStock, o => o.MapFrom(s => s.Variants.Any(v => v.IsActive && v.StockQuantity <= v.LowStockThreshold)));

        CreateMap<ProductImage, ProductImageAdminDto>();
        CreateMap<ProductOptionValue, ProductOptionValueAdminDto>();
        CreateMap<ProductOption, ProductOptionAdminDto>()
            .ForMember(d => d.Values, o => o.MapFrom(s => s.Values.Where(v => v.IsActive).OrderBy(v => v.SortOrder)));
        CreateMap<ProductVariant, ProductVariantAdminDto>();
        CreateMap<Product, ProductAdminDetailDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.InitialStock, o => o.Ignore())
            .ForMember(d => d.Images, o => o.MapFrom(s => s.Images.Where(i => i.IsActive).OrderBy(i => i.SortOrder).ThenBy(i => i.Id)))
            .ForMember(d => d.Options, o => o.MapFrom(s => s.Options.Where(x => x.IsActive).OrderBy(x => x.SortOrder)));

        // ---------- DTO → Entity ----------
        CreateMap<ProductEditDto, Product>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.Slug, o => o.MapFrom(s => s.Slug ?? string.Empty))
            .ForMember(d => d.AverageRating, o => o.Ignore())
            .ForMember(d => d.ReviewCount, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore())
            .ForMember(d => d.Brand, o => o.Ignore())
            .ForMember(d => d.Images, o => o.Ignore())
            .ForMember(d => d.Options, o => o.Ignore())
            .ForMember(d => d.Variants, o => o.Ignore())
            .ForMember(d => d.Reviews, o => o.Ignore());

        // Variants table → the tracked variant (only the columns the table edits).
        CreateMap<ProductVariantUpdateDto, ProductVariant>(MemberList.Source)
            .ForSourceMember(s => s.Id, o => o.DoNotValidate())
            .ForMember(d => d.Id, o => o.Ignore());

        CreateMap<ProductImageUpdateDto, ProductImage>(MemberList.Source)
            .ForSourceMember(s => s.Id, o => o.DoNotValidate())
            .ForMember(d => d.Id, o => o.Ignore());

        // ---------- View models ----------
        CreateMap<ProductListQueryViewModel, ProductAdminQueryDto>()
            .ForMember(d => d.Search, o => o.MapFrom(s => s.Q))
            .ForMember(d => d.CategoryId, o => o.MapFrom(s => s.Category))
            .ForMember(d => d.PageSize, o => o.Ignore());

        CreateMap<PagedResultDto<ProductAdminRowDto>, ProductListViewModel>()
            .ForMember(d => d.Search, o => o.Ignore())
            .ForMember(d => d.CategoryId, o => o.Ignore())
            .ForMember(d => d.Filter, o => o.Ignore())
            .ForMember(d => d.Filters, o => o.Ignore())
            .ForMember(d => d.CategoryOptions, o => o.Ignore())
            .ForMember(d => d.Pager, o => o.Ignore());

        CreateMap<ProductAdminRowDto, ProductRowViewModel>()
            .ForMember(d => d.PriceText, o => o.MapFrom(s => MoneyFormatter.Format(s.Price)))
            .ForMember(d => d.WasText, o => o.MapFrom(s => s.CompareAtPrice > s.Price ? MoneyFormatter.Format(s.CompareAtPrice) : null))
            .ForMember(d => d.StockText, o => o.MapFrom(s => s.TotalStock == 0 ? "Sold out" : $"{s.TotalStock} in stock"))
            .ForMember(d => d.StockTone, o => o.MapFrom(s => s.TotalStock == 0 ? "err" : s.HasLowStock ? "warn" : "ok"))
            .ForMember(d => d.StatusText, o => o.MapFrom(s => !s.IsActive ? "Deactivated" : s.IsPublished ? "Published" : "Draft"))
            .ForMember(d => d.StatusTone, o => o.MapFrom(s => !s.IsActive ? "mute" : s.IsPublished ? "ok" : "warn"));

        CreateMap<ProductAdminDetailDto, ProductFormViewModel>();
        CreateMap<ProductFormViewModel, ProductEditDto>()
            .ForMember(d => d.CategoryId, o => o.MapFrom(s => s.CategoryId ?? 0))
            .ForMember(d => d.InitialStock, o => o.Ignore());
        CreateMap<ProductCreateViewModel, ProductEditDto>()
            .IncludeBase<ProductFormViewModel, ProductEditDto>()
            .ForMember(d => d.InitialStock, o => o.MapFrom(s => s.InitialStock));

        CreateMap<ProductImageAdminDto, ProductImageViewModel>();
        CreateMap<ProductVariantAdminDto, VariantFormViewModel>();
        CreateMap<VariantFormViewModel, ProductVariantUpdateDto>();
        CreateMap<ImageFormViewModel, ProductImageUpdateDto>();

        CreateMap<ProductAdminDetailDto, ProductEditorViewModel>()
            .ForMember(d => d.ViewUrl, o => o.MapFrom(s => "/products/" + s.Slug))
            .ForMember(d => d.AuditText, o => o.MapFrom(s => DateDisplay.Audit(s.CreatedAt, s.CreatedBy, s.UpdatedAt, s.UpdatedBy)))
            .ForMember(d => d.ReviewText, o => o.MapFrom(s => s.ReviewCount == 0 ? "No reviews yet" : $"{s.AverageRating:0.0} stars from {s.ReviewCount} review{(s.ReviewCount == 1 ? "" : "s")}"))
            .ForMember(d => d.TotalStockText, o => o.MapFrom(s => $"{s.Variants.Where(v => v.IsActive).Sum(v => v.StockQuantity)} in stock"))
            .ForMember(d => d.Form, o => o.MapFrom(s => s))
            .ForMember(d => d.OptionsText, o => o.MapFrom(s => OptionTextParser.FormatOptions(s.Options.Select(x =>
                new OptionTextParser.ParsedOption(x.Name, x.Values.Select(v => new OptionTextParser.ParsedValue(v.Value, v.ColorHex)).ToList())))))
            .ForMember(d => d.HasOptions, o => o.MapFrom(s => s.Options.Count > 0))
            .ForMember(d => d.Variants, o => o.MapFrom(s => s.Variants.Where(v => v.IsActive)))
            .ForMember(d => d.InactiveVariantCount, o => o.MapFrom(s => s.Variants.Count(v => !v.IsActive)))
            .ForMember(d => d.Presets, o => o.Ignore())
            .ForMember(d => d.ImageOptions, o => o.Ignore());

        // Uploaded files: the service reads the stream; the controller disposes it.
        CreateMap<IFormFile, UploadedFileDto>()
            .ForMember(d => d.Content, o => o.MapFrom(s => s.OpenReadStream()))
            .ForMember(d => d.FileName, o => o.MapFrom(s => s.FileName))
            .ForMember(d => d.Length, o => o.MapFrom(s => s.Length));
    }
}
