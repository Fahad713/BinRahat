using BinRahat.Web.Data;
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

    public async Task<(IReadOnlyList<Order> Items, int TotalCount)> GetPageAsync(
        int page, int pageSize, OrderStatus? status, string? search, CancellationToken ct = default)
    {
        var query = Query();
        if (status is not null) query = query.Where(o => o.Status == status);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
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
