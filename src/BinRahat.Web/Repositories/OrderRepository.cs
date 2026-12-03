using BinRahat.Web.Data;
using BinRahat.Web.Models.DTOs.Customer;
using BinRahat.Web.Models.DTOs.Dashboard;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Repositories;

public class OrderRepository(ApplicationDbContext context) : GenericRepository<Order>(context), IOrderRepository
{
    private IQueryable<Order> WithDetails() =>
        Query()
            .Include(o => o.Items.Where(i => i.IsActive).OrderBy(i => i.Id))
            .Include(o => o.StatusHistory.Where(h => h.IsActive).OrderBy(h => h.CreatedAt).ThenBy(h => h.Id))
            .AsSplitQuery();

    public Task<Order?> GetByNumberWithDetailsAsync(string orderNumber, CancellationToken ct = default) =>
        WithDetails().FirstOrDefaultAsync(o => o.OrderNumber == orderNumber, ct);

    public Task<Order?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default) =>
        WithDetails().FirstOrDefaultAsync(o => o.Id == id, ct);

    public Task<bool> NumberExistsAsync(string orderNumber, CancellationToken ct = default) =>
        Query(includeInactive: true).AnyAsync(o => o.OrderNumber == orderNumber, ct);

    public async Task<string?> PlaceAsync(Order order, int cartId, CancellationToken ct = default)
    {
        var variantIds = order.Items.Select(i => i.ProductVariantId).Distinct().ToList();
        var variants = await Context.ProductVariants.Where(v => variantIds.Contains(v.Id)).ToListAsync(ct);

        foreach (var line in order.Items)
        {
            var variant = variants.FirstOrDefault(v => v.Id == line.ProductVariantId);
            if (variant is null || !variant.IsActive || variant.StockQuantity < line.Quantity)
                return $"Sorry, {line.ProductName} no longer has enough stock. Please check your cart.";
            variant.StockQuantity -= line.Quantity;
        }

        if (order.DiscountCodeId is int discountId)
        {
            var code = await Context.DiscountCodes.FirstOrDefaultAsync(d => d.Id == discountId, ct);
            if (code is not null) code.UsedCount++;
        }

        var cart = await Context.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.Id == cartId, ct);
        if (cart is not null)
        {
            foreach (var item in cart.Items) item.IsActive = false;
            cart.DiscountCodeText = null;
        }

        Context.Orders.Add(order);
        await Context.SaveChangesAsync(ct);
        return null;
    }

    public async Task<IReadOnlyList<Order>> GetUnconfirmedPlacedBeforeAsync(DateTime cutoff, CancellationToken ct = default) =>
        await Query()
            .Where(o => o.Status == OrderStatus.Pending && o.PlacedAt < cutoff &&
                        ((o.PaymentMethod == PaymentMethod.CashOnDelivery && !o.IsPhoneVerified) ||
                         (o.PaymentMethod != PaymentMethod.CashOnDelivery && o.PaymentStatus != PaymentStatus.Paid)))
            .OrderBy(o => o.PlacedAt)
            .Take(200)
            .ToListAsync(ct);

    public async Task RestockAsync(int orderId, CancellationToken ct = default)
    {
        var lines = await Context.OrderItems.AsNoTracking().Where(i => i.OrderId == orderId && i.IsActive).ToListAsync(ct);
        var ids = lines.Select(l => l.ProductVariantId).ToList();
        var variants = await Context.ProductVariants.Where(v => ids.Contains(v.Id)).ToListAsync(ct);
        foreach (var line in lines)
        {
            var variant = variants.FirstOrDefault(v => v.Id == line.ProductVariantId);
            if (variant is not null) variant.StockQuantity += line.Quantity;
        }
        await Context.SaveChangesAsync(ct);
    }

    public Task<(IReadOnlyList<Order> Items, int TotalCount)> GetPageAsync(
        int page, int pageSize, OrderStatus? status, string? search, CancellationToken ct = default) =>
        GetAdminPageAsync(new OrderAdminQueryDto { Page = page, Status = status, Search = search }, pageSize, ct);

    /// <summary>Orders that count as sales: placed (code entered, paid or moved on by the store), not cancelled or returned.</summary>
    public static readonly System.Linq.Expressions.Expression<Func<Order, bool>> CountsAsSale = o =>
        o.Status != OrderStatus.Cancelled && o.Status != OrderStatus.Returned &&
        (o.Status != OrderStatus.Pending || o.IsPhoneVerified || o.PaymentStatus == PaymentStatus.Paid);

    public async Task<(decimal Revenue, int Orders)> GetSalesSinceAsync(DateTime fromUtc, CancellationToken ct = default)
    {
        var query = Query().Where(CountsAsSale).Where(o => o.PlacedAt >= fromUtc);
        var count = await query.CountAsync(ct);
        var revenue = count == 0 ? 0 : await query.SumAsync(o => o.GrandTotal, ct);
        return (revenue, count);
    }

    public async Task<IReadOnlyList<DailySalesDto>> GetDailySalesAsync(DateTime fromUtc, CancellationToken ct = default)
    {
        var rows = await Query().Where(CountsAsSale).Where(o => o.PlacedAt >= fromUtc)
            .GroupBy(o => o.PlacedAt.AddHours(5).Date)
            .Select(g => new { Day = g.Key, Revenue = g.Sum(o => o.GrandTotal), Orders = g.Count() })
            .ToListAsync(ct);
        return rows.Select(r => new DailySalesDto(DateOnly.FromDateTime(r.Day), r.Revenue, r.Orders)).ToList();
    }

    public async Task<IReadOnlyList<TopProductDto>> GetTopProductsAsync(DateTime fromUtc, int take, CancellationToken ct = default)
    {
        var counted = Query().Where(CountsAsSale).Where(o => o.PlacedAt >= fromUtc).Select(o => o.Id);
        var rows = await Context.OrderItems.AsNoTracking()
            .Where(i => i.IsActive && counted.Contains(i.OrderId))
            .GroupBy(i => i.ProductName)
            .Select(g => new { Name = g.Key, Quantity = g.Sum(i => i.Quantity), Revenue = g.Sum(i => i.LineTotal) })
            .OrderByDescending(x => x.Quantity).ThenByDescending(x => x.Revenue)
            .Take(take)
            .ToListAsync(ct);
        return rows.Select(r => new TopProductDto(r.Name, r.Quantity, r.Revenue)).ToList();
    }

    public async Task<Dictionary<string, CustomerOrderStats>> GetCustomerStatsAsync(IEnumerable<string> userIds, CancellationToken ct = default)
    {
        var ids = userIds.ToList();
        var rows = await Query()
            .Where(o => o.UserId != null && ids.Contains(o.UserId) && o.Status != OrderStatus.Cancelled && o.Status != OrderStatus.Returned)
            .GroupBy(o => o.UserId!)
            .Select(g => new { g.Key, Count = g.Count(), Spent = g.Sum(o => o.GrandTotal) })
            .ToListAsync(ct);
        return rows.ToDictionary(r => r.Key, r => new CustomerOrderStats(r.Count, r.Spent));
    }

    public async Task<(IReadOnlyList<Order> Items, int TotalCount)> GetForUserAsync(string userId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = Query().Where(o => o.UserId == userId);
        var total = await query.CountAsync(ct);
        var items = await query
            .Include(o => o.Items.Where(i => i.IsActive))
            .OrderByDescending(o => o.PlacedAt).ThenByDescending(o => o.Id)
            .Skip((Math.Max(1, page) - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    public async Task<(IReadOnlyList<Order> Items, int TotalCount)> GetAdminPageAsync(OrderAdminQueryDto filter, int pageSize, CancellationToken ct = default)
    {
        var page = filter.Page;
        var query = Query();
        if (filter.Status is not null) query = query.Where(o => o.Status == filter.Status);
        if (filter.Method is not null) query = query.Where(o => o.PaymentMethod == filter.Method);
        if (filter.FromUtc is DateTime from) query = query.Where(o => o.PlacedAt >= from);
        if (filter.ToUtc is DateTime to) query = query.Where(o => o.PlacedAt < to);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(o => o.OrderNumber.Contains(term) || o.CustomerName.Contains(term) || o.Phone.Contains(term) || (o.Email != null && o.Email.Contains(term)));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .Include(o => o.Items.Where(i => i.IsActive))
            .OrderByDescending(o => o.PlacedAt).ThenByDescending(o => o.Id)
            .Skip((Math.Max(1, page) - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }
}
