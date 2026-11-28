using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.DTOs.Payment;

/// <summary>What the development payment simulator received from the store, shown on its fake provider page.</summary>
public class SimulatorRequestDto
{
    public PaymentMethod Method { get; set; }
    public string Reference { get; set; } = string.Empty;
    public string? OrderNumber { get; set; }
    /// <summary>Amount in PKR.</summary>
    public decimal Amount { get; set; }
    /// <summary>True when the store's signature on the request checks out.</summary>
    public bool SignatureValid { get; set; }
    /// <summary>False when the return address is not this site (the simulator then refuses).</summary>
    public bool ReturnUrlAllowed { get; set; }
    /// <summary>The fields exactly as posted, passed back unchanged to the Pay / Decline buttons.</summary>
    public Dictionary<string, string> Fields { get; set; } = [];
}
