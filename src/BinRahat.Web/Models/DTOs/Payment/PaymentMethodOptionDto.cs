using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.DTOs.Payment;

/// <summary>A payment method the checkout page can offer.</summary>
public class PaymentMethodOptionDto
{
    public PaymentMethod Method { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public bool IsSandbox { get; set; }
    public bool RequiresRedirect { get; set; }
}
