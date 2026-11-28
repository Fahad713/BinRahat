namespace BinRahat.Web.Models.Options;

/// <summary>
/// Cart and checkout rules (section "Checkout"). The delivery fee and the free-delivery amount
/// are NOT here: they are store settings the admin edits (Shipping.FlatFee, Shipping.FreeAbove).
/// </summary>
public class CheckoutSettings
{
    public const string SectionName = "Checkout";

    /// <summary>Most of one item a customer can put in the cart.</summary>
    public int MaxQuantityPerLine { get; set; } = 10;

    /// <summary>Text-message codes for cash on delivery orders.</summary>
    public int OtpLength { get; set; } = 6;
    public int OtpExpiryMinutes { get; set; } = 10;
    public int OtpMaxAttempts { get; set; } = 5;
    /// <summary>Seconds a customer waits before asking for a new code.</summary>
    public int OtpResendSeconds { get; set; } = 60;

    /// <summary>
    /// Orders still waiting for their text-message code or online payment after this many hours are
    /// cancelled automatically and their stock is put back (0 turns this off).
    /// </summary>
    public int UnconfirmedOrderExpiryHours { get; set; } = 24;

    /// <summary>How often the store looks for such orders.</summary>
    public int ExpiryCheckMinutes { get; set; } = 30;

    /// <summary>
    /// Development only: show the COD code on the page while SMS is "LogOnly", so the flow can
    /// be tried without a gateway. Ignored outside the Development environment.
    /// </summary>
    public bool ShowOtpInDevelopment { get; set; } = true;
}
