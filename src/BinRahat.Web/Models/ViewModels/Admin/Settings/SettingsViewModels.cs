using System.ComponentModel.DataAnnotations;
using BinRahat.Web.Models.DTOs.Settings;

namespace BinRahat.Web.Models.ViewModels.Admin.Settings;

/// <summary>Store and shipping settings (drawn by EditorTemplates/Object).</summary>
public class StoreSettingsFormViewModel
{
    [Required(ErrorMessage = "Enter the store name.")]
    [StringLength(80)]
    [Display(Name = "Store name", Order = 1, GroupName = "Store")]
    public string StoreName { get; set; } = string.Empty;

    [DataType(DataType.MultilineText)]
    [StringLength(300)]
    [Display(Name = "Footer line", Order = 2, GroupName = "Store", Description = "One short sentence about the brand at the bottom of every page.")]
    public string? FooterTagline { get; set; }

    [Range(0, 100000, ErrorMessage = "Enter 0 or more.")]
    [Display(Name = "Delivery fee (Rs)", Order = 10, GroupName = "Delivery", Description = "Charged once per order. 0 = always free.")]
    public decimal ShippingFlatFee { get; set; }

    [Range(0, 100000000, ErrorMessage = "Enter 0 or more.")]
    [Display(Name = "Free delivery from (Rs)", Order = 11, GroupName = "Delivery", Description = "Orders of at least this much ship free. Leave empty for never.")]
    public decimal? ShippingFreeAbove { get; set; }

    [StringLength(30)]
    [Display(Name = "Phone", Order = 20, GroupName = "Contact (shown in the footer)", Prompt = "042 1234567")]
    public string? ContactPhone { get; set; }

    [StringLength(30)]
    [Display(Name = "WhatsApp", Order = 21, GroupName = "Contact (shown in the footer)", Prompt = "0300 1234567")]
    public string? ContactWhatsApp { get; set; }

    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(120)]
    [DataType(DataType.EmailAddress)]
    [Display(Name = "Email", Order = 22, GroupName = "Contact (shown in the footer)", Prompt = "hello@binrahat.pk")]
    public string? ContactEmail { get; set; }

    [StringLength(80)]
    [Display(Name = "City", Order = 23, GroupName = "Contact (shown in the footer)", Prompt = "Lahore")]
    public string? ContactCity { get; set; }

    [StringLength(300)]
    [DataType(DataType.Url)]
    [Display(Name = "Instagram", Order = 30, GroupName = "Social links", Prompt = "https://instagram.com/…")]
    public string? InstagramUrl { get; set; }

    [StringLength(300)]
    [DataType(DataType.Url)]
    [Display(Name = "Facebook", Order = 31, GroupName = "Social links", Prompt = "https://facebook.com/…")]
    public string? FacebookUrl { get; set; }

    [StringLength(300)]
    [DataType(DataType.Url)]
    [Display(Name = "TikTok", Order = 32, GroupName = "Social links", Prompt = "https://tiktok.com/@…")]
    public string? TikTokUrl { get; set; }
}

public class SettingsPageViewModel<TForm>
{
    public string Title { get; set; } = string.Empty;
    public string? Intro { get; set; }
    public string ActionUrl { get; set; } = string.Empty;
    public TForm Form { get; set; } = default!;
}

public class AnnouncementViewModel
{
    [StringLength(160, ErrorMessage = "Keep it under 160 characters so it fits on phones.")]
    [Display(Name = "Announcement text", Prompt = "Free delivery on orders over Rs 5,000")]
    public string? Text { get; set; }
}

/// <summary>The Payments or Email and SMS page, grouped into cards.</summary>
public class IntegrationSettingsViewModel
{
    public string Section { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Intro { get; set; } = string.Empty;
    public List<IntegrationGroupViewModel> Groups { get; set; } = [];
}

public class IntegrationGroupViewModel
{
    public string Name { get; set; } = string.Empty;
    public List<IntegrationFieldViewModel> Fields { get; set; } = [];
}

public class IntegrationFieldViewModel
{
    /// <summary>Position in the posted list (values[i].Key / values[i].Value).</summary>
    public int Index { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? Help { get; set; }
    public IntegrationFieldKind Kind { get; set; }
    public List<string> Choices { get; set; } = [];
    public string? Value { get; set; }
    public bool IsOn => string.Equals(Value, "true", StringComparison.OrdinalIgnoreCase);
    public bool IsSet { get; set; }
    public bool SavedHere { get; set; }
}

/// <summary>One posted setting.</summary>
public class IntegrationValueViewModel
{
    public string Key { get; set; } = string.Empty;
    public string? Value { get; set; }
}
