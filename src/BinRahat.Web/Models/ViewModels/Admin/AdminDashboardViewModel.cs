using BinRahat.Web.Models.ViewModels.Admin.Orders;

namespace BinRahat.Web.Models.ViewModels.Admin;

public class AdminDashboardViewModel
{
    public string AdminName { get; set; } = string.Empty;
    public string TodayText { get; set; } = string.Empty;

    public string RevenueTodayText { get; set; } = string.Empty;
    public int OrdersToday { get; set; }
    public string Revenue7DaysText { get; set; } = string.Empty;
    public int Orders7Days { get; set; }
    public string Revenue30DaysText { get; set; } = string.Empty;
    public int Orders30Days { get; set; }

    public int ToConfirmCount { get; set; }
    public int ToShipCount { get; set; }
    public int AwaitingCodeCount { get; set; }
    public int PendingReviews { get; set; }
    public int LowStockCount { get; set; }
    public int SoldOutCount { get; set; }
    public int NewCustomers30Days { get; set; }
    public int Subscribers { get; set; }
    public int ActiveProducts { get; set; }

    public List<DashboardBarViewModel> Chart { get; set; } = [];
    public List<AdminOrderRowViewModel> RecentOrders { get; set; } = [];
    public List<DashboardLowStockViewModel> LowStock { get; set; } = [];
    public List<DashboardTopProductViewModel> TopProducts { get; set; } = [];

    /// <summary>Editors see catalog links; support staff don't.</summary>
    public bool CanEditCatalog { get; set; }
}

/// <summary>One day in the 14-day sales chart.</summary>
public class DashboardBarViewModel
{
    public string Label { get; set; } = string.Empty;
    public string Tooltip { get; set; } = string.Empty;
    /// <summary>Bar height as a percentage of the busiest day.</summary>
    public int HeightPercent { get; set; }
}

public class DashboardLowStockViewModel
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
}

public class DashboardTopProductViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string RevenueText { get; set; } = string.Empty;
}
