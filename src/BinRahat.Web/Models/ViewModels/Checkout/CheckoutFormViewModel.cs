using System.ComponentModel.DataAnnotations;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.ViewModels.Checkout;

/// <summary>What the customer types on the checkout page (posted as "Form.*"), mapped to PlaceOrderDto.</summary>
public class CheckoutFormViewModel
{
    /// <summary>Pakistani mobile in any common form: 0300 1234567, 03001234567, +92 300 1234567.</summary>
    public const string MobilePattern = @"^\s*(\+?\s*92|0092|0)?[\s-]*3\d{2}[\s-]*\d{7}\s*$";

    /// <summary>Provinces and territories for the select.</summary>
    public static IReadOnlyList<string> Provinces { get; } =
    [
        "Punjab", "Sindh", "Khyber Pakhtunkhwa", "Balochistan", "Islamabad Capital Territory", "Gilgit-Baltistan", "Azad Jammu and Kashmir"
    ];

    // ---------- Step 1: contact ----------
    [Required(ErrorMessage = "Enter your full name.")]
    [StringLength(150, ErrorMessage = "Please keep your name under 150 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter your mobile number.")]
    [RegularExpression(MobilePattern, ErrorMessage = "Enter a Pakistani mobile number, e.g. 0300 1234567.")]
    [Display(Name = "Mobile number")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Enter a valid email address, or leave it empty.")]
    [StringLength(256)]
    [Display(Name = "Email (optional)")]
    public string? Email { get; set; }

    // ---------- Step 1: address ----------
    [Required(ErrorMessage = "Enter your street address.")]
    [StringLength(250, ErrorMessage = "Please keep the address under 250 characters.")]
    [Display(Name = "Street address")]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Please keep this under 250 characters.")]
    [Display(Name = "Apartment, area or landmark (optional)")]
    public string? AddressLine2 { get; set; }

    [Required(ErrorMessage = "Enter your city.")]
    [StringLength(80, ErrorMessage = "Please keep the city under 80 characters.")]
    [Display(Name = "City")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose your province.")]
    [StringLength(80)]
    [Display(Name = "Province")]
    public string? Province { get; set; }

    [RegularExpression(@"^\s*\d{5}\s*$", ErrorMessage = "Postal codes have 5 digits.")]
    [Display(Name = "Postal code (optional)")]
    public string? PostalCode { get; set; }

    [StringLength(1000, ErrorMessage = "Please keep the note under 1000 characters.")]
    [Display(Name = "Order note (optional)")]
    public string? CustomerNote { get; set; }

    // ---------- Step 3: payment ----------
    [Required(ErrorMessage = "Choose how you'd like to pay.")]
    [Display(Name = "Payment method")]
    public PaymentMethod? PaymentMethod { get; set; }
}
