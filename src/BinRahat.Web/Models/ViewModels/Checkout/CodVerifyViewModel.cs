using System.ComponentModel.DataAnnotations;

namespace BinRahat.Web.Models.ViewModels.Checkout;

/// <summary>/checkout/verify/{orderNumber}: the cash on delivery text-message code page.</summary>
public class CodVerifyViewModel
{
    public const int CodeLength = 6;

    public string OrderNumber { get; set; } = string.Empty;
    public string? GrandTotalText { get; set; }

    [Required(ErrorMessage = "Enter the 6-digit code we sent you.")]
    [RegularExpression(@"^\s*\d{6}\s*$", ErrorMessage = "The code has 6 digits.")]
    [Display(Name = "Code")]
    public string? Code { get; set; }

    /// <summary>e.g. 0300 ***4567 (kept in a hidden field so a wrong code does not send a new one).</summary>
    public string? MaskedPhone { get; set; }
    /// <summary>Seconds before "Send a new code" works again (0 = now).</summary>
    public int ResendAfterSeconds { get; set; }

    /// <summary>A problem to show in red (e.g. the text message could not be sent).</summary>
    public string? Error { get; set; }
    /// <summary>Good news to show, e.g. "We sent you a new code."</summary>
    public string? Notice { get; set; }

    /// <summary>Development only: the code itself, shown in a clearly marked box.</summary>
    public string? DevelopmentCode { get; set; }
}
