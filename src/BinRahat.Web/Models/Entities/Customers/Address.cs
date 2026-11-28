using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Models.Entities.Identity;

namespace BinRahat.Web.Models.Entities.Customers;

public class Address : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string Label { get; set; } = "Home";
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string? Province { get; set; }
    public string? PostalCode { get; set; }
    public bool IsDefault { get; set; }

    public ApplicationUser User { get; set; } = null!;
}
