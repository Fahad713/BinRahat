using AutoMapper;
using BinRahat.Web.Models.DTOs.Category;
using BinRahat.Web.Models.ViewModels.Admin.Catalog;

namespace BinRahat.Web.Mapping;

/// <summary>Admin catalog maps: categories (products have their own profile).</summary>
public class AdminCatalogProfile : Profile
{
    public AdminCatalogProfile()
    {
        CreateMap<CategoryDto, CategoryFormViewModel>();
        CreateMap<CategoryFormViewModel, CreateCategoryDto>();
        CreateMap<CategoryFormViewModel, UpdateCategoryDto>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Slug, o => o.MapFrom(s => s.Slug ?? string.Empty));

        CreateMap<CategoryAdminDto, CategoryRowViewModel>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.Category.Id))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.Slug, o => o.MapFrom(s => s.Category.Slug))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.Category.ImageUrl))
            .ForMember(d => d.IsChild, o => o.MapFrom(s => s.Depth > 0))
            .ForMember(d => d.SortOrder, o => o.MapFrom(s => s.Category.SortOrder))
            .ForMember(d => d.ShowInMenu, o => o.MapFrom(s => s.Category.ShowInMenu))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.Category.IsActive));
    }
}
