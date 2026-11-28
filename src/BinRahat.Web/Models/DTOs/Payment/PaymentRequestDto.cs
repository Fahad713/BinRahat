using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.DTOs.Payment;

/// <summary>What a gateway needs to start a payment for an order.</summary>
public class PaymentRequestDto
{
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public PaymentMethod Method { get; set; }
    /// <summary>Amount in PKR.</summary>
    public decimal Amount { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerEmail { get; set; }
    public string CustomerPhone { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>Unique reference for this attempt; set by the payment service.</summary>
    public string TransactionReference { get; set; } = string.Empty;
}
