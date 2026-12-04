using AutoMapper;
using BinRahat.Web.Models.DTOs.Dashboard;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Admin.Dashboard;

/// <inheritdoc cref="IAdminDashboardService"/>
public class AdminDashboardService(
    IOrderRepository orders,
    IProductRepository products,
    IProductVariantRepository variants,
    IReviewRepository reviews,
    IUserRepository users,
    INewsletterSubscriberRepository subscribers,
    IMapper mapper,
    TimeProvider clock) : IAdminDashboardService
{
    public async Task<DashboardDto> GetAsync(CancellationToken ct = default)
    {
        var nowUtc = clock.GetUtcNow().UtcDateTime;
        var todayPk = DateDisplay.ToPakistan(nowUtc).Date;
        DateTime StartOfPkDay(int daysAgo) => DateDisplay.FromPakistan(todayPk.AddDays(-daysAgo));

        var dto = new DashboardDto();
        (dto.RevenueToday, dto.OrdersToday) = await orders.GetSalesSinceAsync(StartOfPkDay(0), ct);
        (dto.Revenue7Days, dto.Orders7Days) = await orders.GetSalesSinceAsync(StartOfPkDay(6), ct);
        (dto.Revenue30Days, dto.Orders30Days) = await orders.GetSalesSinceAsync(StartOfPkDay(29), ct);

        dto.ToConfirmCount = await orders.CountAsync(o => o.Status == OrderStatus.Pending && (o.IsPhoneVerified || o.PaymentStatus == PaymentStatus.Paid), ct: ct);
        dto.ToShipCount = await orders.CountAsync(o => o.Status == OrderStatus.Confirmed || o.Status == OrderStatus.Processing, ct: ct);
        dto.AwaitingCodeCount = await orders.CountAsync(o => o.Status == OrderStatus.Pending && o.PaymentMethod == PaymentMethod.CashOnDelivery && !o.IsPhoneVerified, ct: ct);
        dto.PendingReviews = await reviews.CountAsync(r => !r.IsApproved, ct: ct);
        (dto.LowStockCount, dto.SoldOutCount) = await variants.CountStockAlertsAsync(ct);
        dto.NewCustomers30Days = await users.CountCustomersSinceAsync(StartOfPkDay(29), ct);
        dto.Subscribers = await subscribers.CountAsync(ct: ct);
        dto.ActiveProducts = await products.CountAsync(ct: ct);

        // Every one of the last 14 days, including days with no sales.
        var daily = (await orders.GetDailySalesAsync(StartOfPkDay(13), ct)).ToDictionary(d => d.Day);
        dto.Last14Days = Enumerable.Range(0, 14)
            .Select(i => DateOnly.FromDateTime(todayPk.AddDays(i - 13)))
            .Select(day => daily.GetValueOrDefault(day) ?? new DailySalesDto(day, 0, 0))
            .ToList();

        var (recent, _) = await orders.GetPageAsync(1, 8, null, null, ct);
        dto.RecentOrders = mapper.Map<List<OrderSummaryDto>>(recent);
        dto.LowStock = mapper.Map<List<LowStockDto>>(await variants.GetLowStockAsync(8, ct));
        dto.TopProducts = (await orders.GetTopProductsAsync(StartOfPkDay(29), 5, ct)).ToList();
        return dto;
    }
}
