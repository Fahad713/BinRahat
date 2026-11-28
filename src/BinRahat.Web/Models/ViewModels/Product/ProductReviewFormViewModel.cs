using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BinRahat.Web.Models.ViewModels.Product;

/// <summary>"Write a review" form on the product page. Posted to /products/{slug}/reviews.</summary>
public class ProductReviewFormViewModel
{
    /// <summary>Set by the controller from the product in the URL, never from the form.</summary>
    [BindNever]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Enter your name.")]
    [StringLength(100, ErrorMessage = "Keep your name under 100 characters.")]
    [Display(Name = "Your name")]
    public string Name { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(256)]
    [Display(Name = "Email (optional, never shown)")]
    public string? Email { get; set; }

    [Range(1, 5, ErrorMessage = "Choose a rating from 1 to 5 stars.")]
    [Display(Name = "Your rating")]
    public int Rating { get; set; }

    [StringLength(150, ErrorMessage = "Keep the title under 150 characters.")]
    [Display(Name = "Title")]
    public string? Title { get; set; }

    [Required(ErrorMessage = "Write a few words about the product.")]
    [StringLength(4000, MinimumLength = 10, ErrorMessage = "Write at least 10 characters (up to 4,000).")]
    [Display(Name = "Your review")]
    public string Body { get; set; } = string.Empty;
}
