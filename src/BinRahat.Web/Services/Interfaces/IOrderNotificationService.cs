using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Order emails (when the customer gave one) and text messages for placed, confirmed, shipped and delivered.</summary>
public interface IOrderNotificationService
{
    /// <summary>Returns true when at least one message was sent (or logged, while no provider is set up).</summary>
    Task<bool> NotifyAsync(OrderDetailDto order, OrderNotificationEvent notificationEvent, CancellationToken ct = default);
}
