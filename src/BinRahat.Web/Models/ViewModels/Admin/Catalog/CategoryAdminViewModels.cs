using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Models.ViewModels.Admin.Catalog;

public class CategoryFormViewModel
{
    [Required(ErrorMessage = "Enter the category name.")]
    [StringLength(120)]
    [Display(Name = "Name", Order = 1)]
    public string Name { get; set; } = string.Empty;

    [UIHint("Select")]
    [Display(Name = "Inside", Order = 2, Prompt = "Top level (in the main menu)", Description = "Pick a parent to make this a sub-category, e.g. Men → Shirts.")]
    public int? ParentCategoryId { get; set; }

    [StringLength(140)]
    [Display(Name = "Link name", Order = 3, Description = "The shop page opens at /shop/{link name}. Leave empty to make it from the name.")]
    public string? Slug { get; set; }

    [Range(0, 9999)]
    [Display(Name = "Sort order", Order = 4, Description = "Lower numbers come first in menus.")]
    public int SortOrder { get; set; }

    [Display(Name = "Show in the menu", Order = 5)]
    public bool ShowInMenu { get; set; } = true;

    [DataType(DataType.MultilineText)]
    [StringLength(2000)]
    [Display(Name = "Description", Order = 6, Description = "Shown at the top of the category page.")]
    public string? Description { get; set; }

    [UIHint("Image")]
    [StringLength(500)]
    [Display(Name = "Tile image (homepage)", Order = 7, GroupName = "Images")]
    public string? ImageUrl { get; set; }

    [UIHint("Image")]
    [StringLength(500)]
    [Display(Name = "Banner image (category page)", Order = 8, GroupName = "Images")]
    public string? BannerImageUrl { get; set; }

    [StringLength(160)]
    [Display(Name = "Search title", Order = 9, GroupName = "Search engines", Description = "Leave empty to use the name.")]
    public string? MetaTitle { get; set; }

    [DataType(DataType.MultilineText)]
    [StringLength(320)]
    [Display(Name = "Search description", Order = 10, GroupName = "Search engines")]
    public string? MetaDescription { get; set; }

    [HiddenInput(DisplayValue = false)]
    public bool IsActive { get; set; } = true;
}

public class CategoryRowViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsChild { get; set; }
    public string? ParentName { get; set; }
    public int ProductCount { get; set; }
    public int SortOrder { get; set; }
    public bool ShowInMenu { get; set; }
    public bool IsActive { get; set; }
}

public class CategoryListViewModel
{
    public List<CategoryRowViewModel> Rows { get; set; } = [];
    public bool ShowInactive { get; set; }
}
