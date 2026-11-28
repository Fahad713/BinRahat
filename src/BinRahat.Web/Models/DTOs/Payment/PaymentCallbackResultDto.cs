using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.DTOs.Payment;

/// <summary>Result of checking a gateway's return/callback data.</summary>
public class PaymentCallbackResultDto
{
    public bool IsValidSignature { get; set; }
    public PaymentStatus Status { get; set; }
    public string TransactionReference { get; set; } = string.Empty;
    public string? ProviderTransactionId { get; set; }
    public string? ResponseCode { get; set; }
    public string? ResponseMessage { get; set; }

    /// <summary>The order this payment belongs to (filled by the payment service from its records).</summary>
    public int? OrderId { get; set; }
}
