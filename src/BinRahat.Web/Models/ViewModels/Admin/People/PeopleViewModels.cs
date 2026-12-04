using System.ComponentModel.DataAnnotations;
using BinRahat.Web.Models.ViewModels.Account;
using BinRahat.Web.Models.ViewModels.Admin.Orders;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BinRahat.Web.Models.ViewModels.Admin.People;

// ---------- Customers ----------
public class CustomerRowViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneText { get; set; }
    public string JoinedText { get; set; } = string.Empty;
    public string LastLoginText { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public string SpentText { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class CustomerDetailViewModel : CustomerRowViewModel
{
    public string? PhoneHref { get; set; }
    public int WishlistCount { get; set; }
    public List<AddressCardViewModel> Addresses { get; set; } = [];
    public List<AdminOrderRowViewModel> Orders { get; set; } = [];
}

// ---------- Staff ----------
public class StaffRowViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string RoleDescription { get; set; } = string.Empty;
    public string JoinedText { get; set; } = string.Empty;
    public string LastLoginText { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsYou { get; set; }
}

public class StaffDetailViewModel
{
    public StaffRowViewModel Member { get; set; } = new();
    public List<SelectListItem> RoleOptions { get; set; } = [];
    public StaffPasswordViewModel Password { get; set; } = new();
}

/// <summary>A role and what it can do (shown on the staff page).</summary>
public class RoleCardViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ActiveCount { get; set; }
}

public class StaffListViewModel
{
    public Common.AdminListViewModel<StaffRowViewModel> List { get; set; } = new();
    public List<RoleCardViewModel> Roles { get; set; } = [];
}

/// <summary>Adding a staff member (drawn by EditorTemplates/Object).</summary>
public class StaffCreateViewModel
{
    [Required(ErrorMessage = "Enter their name.")]
    [StringLength(150)]
    [Display(Name = "Full name", Order = 1)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter their email.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [DataType(DataType.EmailAddress)]
    [Display(Name = "Email (their sign-in name)", Order = 2)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a role.")]
    [UIHint("Select")]
    [Display(Name = "Role", Order = 3, Prompt = "Choose a role")]
    public string Role { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a starting password.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Use at least 8 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "Starting password", Order = 4, Description = "Share it with them privately. They can change it under \"Change my password\".")]
    public string Password { get; set; } = string.Empty;
}

public class StaffPasswordViewModel
{
    [Required(ErrorMessage = "Choose a new password.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Use at least 8 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string NewPassword { get; set; } = string.Empty;
}
