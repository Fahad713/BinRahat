using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.DTOs.Payment;

/// <summary>
/// How to continue after starting a payment:
/// a hosted gateway returns <see cref="RedirectUrl"/> + <see cref="FormFields"/> (auto-posted by the browser);
/// cash on delivery returns no redirect and <see cref="RequiresOtp"/> = true.
/// </summary>
public class PaymentInitiationResultDto
{
    public bool Succeeded { get; set; }
    public PaymentMethod Method { get; set; }
    public string TransactionReference { get; set; } = string.Empty;
    public string? RedirectUrl { get; set; }
    public Dictionary<string, string> FormFields { get; set; } = [];
    public bool RequiresOtp { get; set; }
    public bool IsSandbox { get; set; }
    public string? Message { get; set; }

    public static PaymentInitiationResultDto Fail(PaymentMethod method, string message) =>
        new() { Succeeded = false, Method = method, Message = message };
}
