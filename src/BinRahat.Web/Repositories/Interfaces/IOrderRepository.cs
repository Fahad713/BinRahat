using BinRahat.Web.Models.DTOs.Customer;
using BinRahat.Web.Models.DTOs.Dashboard;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Repositories.Interfaces;

/// <summary>Data access for <see cref="Order"/>.</summary>
public interface IOrderRepository : IGenericRepository<Order>
{
    /// <summary>An order with its lines and status history.</summary>
    Task<Order?> GetByNumberWithDetailsAsync(string orderNumber, CancellationToken ct = default);

    Task<Order?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);

    Task<bool> NumberExistsAsync(string orderNumber, CancellationToken ct = default);

    /// <summary>
    /// Saves a new order in one step: takes the stock, counts the discount code use and empties the cart.
    /// Returns an error (and saves nothing) when an item no longer has enough stock.
    /// </summary>
    Task<string?> PlaceAsync(Order order, int cartId, CancellationToken ct = default);

    /// <summary>
    /// Pending orders placed before <paramref name="cutoff"/> that never got confirmed:
    /// cash on delivery without the text-message code, or online payment not received.
    /// </summary>
    Task<IReadOnlyList<Order>> GetUnconfirmedPlacedBeforeAsync(DateTime cutoff, CancellationToken ct = default);

    /// <summary>Puts the stock of a cancelled order back.</summary>
    Task RestockAsync(int orderId, CancellationToken ct = default);

    /// <summary>Admin list, newest first; <paramref name="search"/> matches order number, name, phone or email.</summary>
    Task<(IReadOnlyList<Order> Items, int TotalCount)> GetPageAsync(int page, int pageSize, OrderStatus? status, string? search, CancellationToken ct = default);

    /// <summary>Admin list with every filter (status, search, payment method, placed between two UTC times).</summary>
    Task<(IReadOnlyList<Order> Items, int TotalCount)> GetAdminPageAsync(OrderAdminQueryDto query, int pageSize, CancellationToken ct = default);

    /// <summary>Order count and money spent per customer (cancelled and returned orders left out).</summary>
    Task<Dictionary<string, CustomerOrderStats>> GetCustomerStatsAsync(IEnumerable<string> userIds, CancellationToken ct = default);

    // ---------- Dashboard ----------
    /// <summary>Money and number of orders that count as sales (placed, not cancelled or returned) since this UTC time.</summary>
    Task<(decimal Revenue, int Orders)> GetSalesSinceAsync(DateTime fromUtc, CancellationToken ct = default);

    /// <summary>Sales per Pakistan day since this UTC time.</summary>
    Task<IReadOnlyList<DailySalesDto>> GetDailySalesAsync(DateTime fromUtc, CancellationToken ct = default);

    /// <summary>Best sellers by quantity since this UTC time.</summary>
    Task<IReadOnlyList<TopProductDto>> GetTopProductsAsync(DateTime fromUtc, int take, CancellationToken ct = default);

    /// <summary>A customer's own orders, newest first.</summary>
    Task<(IReadOnlyList<Order> Items, int TotalCount)> GetForUserAsync(string userId, int page, int pageSize, CancellationToken ct = default);
}
