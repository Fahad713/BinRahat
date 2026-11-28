using System.ComponentModel.DataAnnotations;

namespace BinRahat.Web.Models.ViewModels.Newsletter;

public class NewsletterSignupViewModel
{
    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    public string? Source { get; set; }
}
