using BinRahat.Web.Models.DTOs.Address;
using BinRahat.Web.Models.DTOs.Order;

namespace BinRahat.Web.Models.DTOs.Customer;

/// <summary>A customer account in the admin list.</summary>
public class CustomerSummaryDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
}

/// <summary>One customer with their addresses and orders.</summary>
public class CustomerDetailDto : CustomerSummaryDto
{
    public List<AddressDto> Addresses { get; set; } = [];
    public List<OrderSummaryDto> RecentOrders { get; set; } = [];
    public int WishlistCount { get; set; }
}

/// <summary>Order count and money spent (cancelled and returned orders left out).</summary>
public record CustomerOrderStats(int OrderCount, decimal TotalSpent);
