using System.ComponentModel.DataAnnotations;

namespace BinRahat.Web.Models.ViewModels.Admin.Catalog;

// The attributes on these form view models decide the admin form: labels, order, sections, field types and validation.

public class BrandFormViewModel
{
    [Required(ErrorMessage = "Enter the brand name.")]
    [StringLength(120)]
    [Display(Name = "Name", Order = 1)]
    public string Name { get; set; } = string.Empty;

    [StringLength(140)]
    [Display(Name = "Link name", Order = 2, Description = "Used in web addresses. Leave empty to make it from the name.")]
    public string? Slug { get; set; }

    [UIHint("Image")]
    [StringLength(500)]
    [Display(Name = "Logo", Order = 3)]
    public string? LogoUrl { get; set; }

    [DataType(DataType.MultilineText)]
    [StringLength(1000)]
    [Display(Name = "Description", Order = 4)]
    public string? Description { get; set; }

    [Range(0, 9999)]
    [Display(Name = "Sort order", Order = 5, Description = "Lower numbers come first.")]
    public int SortOrder { get; set; }

    [Display(Name = "Show in the homepage brand strip", Order = 6)]
    public bool ShowOnHome { get; set; }
}

public class BrandRowViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public int SortOrder { get; set; }
    public bool ShowOnHome { get; set; }
    public bool IsActive { get; set; }
}

public class AttributeFormViewModel
{
    [Required(ErrorMessage = "Enter a name, e.g. Size.")]
    [StringLength(60)]
    [Display(Name = "Name", Order = 1, Prompt = "Size")]
    public string Name { get; set; } = string.Empty;

    [Range(0, 9999)]
    [Display(Name = "Sort order", Order = 2)]
    public int SortOrder { get; set; }

    [Required(ErrorMessage = "Add at least one value.")]
    [DataType(DataType.MultilineText)]
    [StringLength(2000)]
    [Display(Name = "Values", Order = 3, Prompt = "S, M, L, XL",
        Description = "Separate values with commas or new lines. For colours add the swatch after the name, e.g. Black #1C1A18, Tan #B38F55.")]
    public string ValuesText { get; set; } = string.Empty;
}

public class AttributeRowViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public List<AttributeValueChipViewModel> Values { get; set; } = [];
    public bool IsActive { get; set; }
}

public class AttributeValueChipViewModel
{
    public string Value { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
}
