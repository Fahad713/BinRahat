using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Models.Entities.Customers;

/// <summary>One-time SMS code (e.g. to verify cash on delivery orders). Only a hash of the code is stored.</summary>
public class OtpCode : BaseEntity
{
    public string Phone { get; set; } = string.Empty;
    public string CodeHash { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; }
    public string? Reference { get; set; }
    public DateTime ExpiresAt { get; set; }
    public int Attempts { get; set; }
    public DateTime? ConsumedAt { get; set; }
}
