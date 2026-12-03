using BinRahat.Web.Models.DTOs.Order;

namespace BinRahat.Web.Models.DTOs.Dashboard;

/// <summary>Sales of one day (Pakistan date).</summary>
public record DailySalesDto(DateOnly Day, decimal Revenue, int Orders);

/// <summary>A best seller over a period.</summary>
public record TopProductDto(string ProductName, int Quantity, decimal Revenue);

/// <summary>A variant at or below its low-stock alert.</summary>
public record LowStockDto(int ProductId, string ProductName, string VariantTitle, int StockQuantity);

/// <summary>Everything on the admin dashboard.</summary>
public class DashboardDto
{
    public decimal RevenueToday { get; set; }
    public int OrdersToday { get; set; }
    public decimal Revenue7Days { get; set; }
    public int Orders7Days { get; set; }
    public decimal Revenue30Days { get; set; }
    public int Orders30Days { get; set; }

    /// <summary>Placed orders waiting for the store to confirm them.</summary>
    public int ToConfirmCount { get; set; }
    /// <summary>Confirmed or being prepared, not yet shipped.</summary>
    public int ToShipCount { get; set; }
    /// <summary>Cash on delivery orders still waiting for the customer's text-message code.</summary>
    public int AwaitingCodeCount { get; set; }
    public int PendingReviews { get; set; }
    public int LowStockCount { get; set; }
    public int SoldOutCount { get; set; }
    public int NewCustomers30Days { get; set; }
    public int Subscribers { get; set; }
    public int ActiveProducts { get; set; }

    public List<DailySalesDto> Last14Days { get; set; } = [];
    public List<OrderSummaryDto> RecentOrders { get; set; } = [];
    public List<LowStockDto> LowStock { get; set; } = [];
    public List<TopProductDto> TopProducts { get; set; } = [];
}
