using System.ComponentModel.DataAnnotations;
using BinRahat.Web.Models.ViewModels.Catalog;
using BinRahat.Web.Models.ViewModels.Shop;

namespace BinRahat.Web.Models.ViewModels.Account;

/// <summary>Which item of the account menu is open.</summary>
public enum AccountSection
{
    Overview,
    Orders,
    Addresses,
    Wishlist,
    Profile
}

/// <summary>/account: a greeting, recent orders, the default address and shortcuts.</summary>
public class AccountDashboardViewModel
{
    public string FirstName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public int WishlistCount { get; set; }
    public List<AccountOrderRowViewModel> RecentOrders { get; set; } = [];
    public AddressCardViewModel? DefaultAddress { get; set; }
}

public class AccountOrderRowViewModel
{
    public string OrderNumber { get; set; } = string.Empty;
    public string PlacedAtText { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string StatusTone { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public string GrandTotalText { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

public class AccountOrdersViewModel
{
    public List<AccountOrderRowViewModel> Orders { get; set; } = [];
    public int TotalCount { get; set; }
    public PagerViewModel Pager { get; set; } = new();
}

/// <summary>A saved address shown as a card.</summary>
public class AddressCardViewModel
{
    public int Id { get; set; }
    public string Label { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneText { get; set; } = string.Empty;
    public List<string> Lines { get; set; } = [];
    public bool IsDefault { get; set; }
}

public class AddressFormViewModel
{
    [StringLength(40)]
    [Display(Name = "Label", Prompt = "Home, Office…")]
    public string Label { get; set; } = "Home";

    [Required(ErrorMessage = "Enter the name of the person receiving the parcel.")]
    [StringLength(150)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a mobile number.")]
    [StringLength(20)]
    [Display(Name = "Mobile number", Prompt = "0300 1234567")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the street address.")]
    [StringLength(250)]
    [Display(Name = "Address", Prompt = "House, street, area")]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Apartment, landmark (optional)")]
    public string? AddressLine2 { get; set; }

    [Required(ErrorMessage = "Enter the city.")]
    [StringLength(80)]
    [Display(Name = "City")]
    public string City { get; set; } = string.Empty;

    [StringLength(80)]
    [Display(Name = "Province (optional)")]
    public string? Province { get; set; }

    [StringLength(12)]
    [Display(Name = "Postal code (optional)")]
    public string? PostalCode { get; set; }

    [Display(Name = "Use this as my default address")]
    public bool IsDefault { get; set; }
}

public class AddressEditPageViewModel
{
    public int? Id { get; set; }
    public AddressFormViewModel Form { get; set; } = new();
    public List<string> Provinces { get; set; } = [];
}

public class AccountAddressesViewModel
{
    public List<AddressCardViewModel> Addresses { get; set; } = [];
    public bool CanAddMore { get; set; }
}

public class AccountWishlistViewModel
{
    public List<ProductCardViewModel> Products { get; set; } = [];
}

/// <summary>Profile page: details form and password form.</summary>
public class AccountProfilePageViewModel
{
    public ProfileFormViewModel Profile { get; set; } = new();
    public ChangePasswordViewModel Password { get; set; } = new();
    public string Email { get; set; } = string.Empty;
    public string MemberSinceText { get; set; } = string.Empty;
}

public class ProfileFormViewModel
{
    [Required(ErrorMessage = "Enter your name.")]
    [StringLength(150)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Mobile number", Prompt = "0300 1234567")]
    public string? PhoneNumber { get; set; }
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Enter your current password.")]
    [DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a new password.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Use at least 8 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Repeat the new password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "The passwords do not match.")]
    [Display(Name = "Repeat new password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    /// <summary>After sending: show the "check your email" message.</summary>
    public bool Sent { get; set; }
    /// <summary>Development only, while email is in test mode.</summary>
    public string? DevelopmentLink { get; set; }
}

public class ResetPasswordViewModel
{
    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a new password.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Use at least 8 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Repeat the new password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "The passwords do not match.")]
    [Display(Name = "Repeat new password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
