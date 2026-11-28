using BinRahat.Web.Models.Entities.Common;
using BinRahat.Web.Models.Entities.Customers;
using Microsoft.AspNetCore.Identity;

namespace BinRahat.Web.Models.Entities.Identity;

/// <summary>Login account for customers and admins (roles: Admin, Customer).</summary>
public class ApplicationUser : IdentityUser, IAuditable
{
    public string FullName { get; set; } = string.Empty;
    public DateTime? LastLoginAt { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public ICollection<Address> Addresses { get; set; } = new List<Address>();
}
