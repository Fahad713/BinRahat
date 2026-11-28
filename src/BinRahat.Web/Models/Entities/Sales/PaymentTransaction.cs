using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.Entities.Sales;

/// <summary>Every attempt to pay an order, with the raw gateway request/response for troubleshooting.</summary>
public class PaymentTransaction : BaseEntity
{
    public int OrderId { get; set; }
    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string TransactionReference { get; set; } = string.Empty;
    public string? ProviderTransactionId { get; set; }
    public string? ProviderResponseCode { get; set; }
    public string? ProviderResponseMessage { get; set; }
    public string? RequestPayload { get; set; }
    public string? ResponsePayload { get; set; }
    public bool IsSandbox { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Order Order { get; set; } = null!;
}
