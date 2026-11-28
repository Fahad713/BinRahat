using System.Net;
using System.Text;
using BinRahat.Web.Models.DTOs.Notification;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Sales;

/// <summary>
/// Builds the order emails (black and gold, inline styles so every mail app shows them) and the
/// short text messages, then sends them through <see cref="INotificationService"/>, which logs every attempt.
/// </summary>
public class OrderNotificationService(
    INotificationService notifications,
    IStoreSettingService storeSettings,
    IOptionsMonitor<PaymentSettings> paymentOptions,
    ILogger<OrderNotificationService> logger) : IOrderNotificationService
{
    private string BaseUrl => paymentOptions.CurrentValue.SiteBaseUrl.TrimEnd('/');

    public async Task<bool> NotifyAsync(OrderDetailDto order, OrderNotificationEvent notificationEvent, CancellationToken ct = default)
    {
        var anySent = false;
        try
        {
            var store = await storeSettings.GetStoreInfoAsync(ct);
            var trackUrl = $"{BaseUrl}/track-order?number={Uri.EscapeDataString(order.OrderNumber)}";

            var sms = await notifications.SendSmsAsync(new SmsMessageDto
            {
                PhoneNumber = order.Phone,
                Message = SmsText(order, notificationEvent, trackUrl)
            }, ct);
            anySent |= sms.Succeeded;

            if (!string.IsNullOrWhiteSpace(order.Email))
            {
                var email = await notifications.SendEmailAsync(new EmailMessageDto
                {
                    To = order.Email,
                    ToName = order.CustomerName,
                    Subject = Subject(order, notificationEvent),
                    HtmlBody = EmailHtml(order, notificationEvent, trackUrl, store.ContactPhone ?? store.ContactWhatsApp),
                    ReplyTo = store.ContactEmail
                }, ct);
                anySent |= email.Succeeded;
            }
        }
        catch (Exception ex)
        {
            // A message problem must never undo or block the order itself.
            logger.LogError(ex, "Order {OrderNumber}: {Event} notification failed", order.OrderNumber, notificationEvent);
        }
        return anySent;
    }

    public static string Subject(OrderDetailDto order, OrderNotificationEvent e) => e switch
    {
        OrderNotificationEvent.Placed => $"Thank you, we've received order {order.OrderNumber}",
        OrderNotificationEvent.Confirmed => $"Order {order.OrderNumber} is confirmed",
        OrderNotificationEvent.Shipped => $"Order {order.OrderNumber} is on its way",
        OrderNotificationEvent.Delivered => $"Order {order.OrderNumber} has been delivered",
        _ => $"Update on order {order.OrderNumber}"
    };

    public static string SmsText(OrderDetailDto order, OrderNotificationEvent e, string trackUrl)
    {
        var total = MoneyFormatter.Format(order.GrandTotal);
        return e switch
        {
            OrderNotificationEvent.Placed => order.PaymentMethod == PaymentMethod.CashOnDelivery
                ? $"Bin Rahat: thank you! Order {order.OrderNumber} received. Total {total}, pay cash on delivery. Track: {trackUrl}"
                : $"Bin Rahat: thank you! Order {order.OrderNumber} received and paid ({total}). Track: {trackUrl}",
            OrderNotificationEvent.Confirmed => $"Bin Rahat: order {order.OrderNumber} is confirmed and being prepared. Track: {trackUrl}",
            OrderNotificationEvent.Shipped => $"Bin Rahat: order {order.OrderNumber} has shipped{Courier(order)}. Track: {trackUrl}",
            OrderNotificationEvent.Delivered => $"Bin Rahat: order {order.OrderNumber} was delivered. Thank you for shopping with us.",
            _ => $"Bin Rahat: update on order {order.OrderNumber}. Track: {trackUrl}"
        };
    }

    private static string Courier(OrderDetailDto order) =>
        string.IsNullOrWhiteSpace(order.CourierName) ? ""
        : string.IsNullOrWhiteSpace(order.TrackingNumber) ? $" with {order.CourierName}"
        : $" with {order.CourierName} (tracking {order.TrackingNumber})";

    private static string Intro(OrderDetailDto order, OrderNotificationEvent e) => e switch
    {
        OrderNotificationEvent.Placed => order.PaymentMethod == PaymentMethod.CashOnDelivery
            ? "Thank you for your order. We'll confirm it shortly and you'll pay in cash when it arrives."
            : "Thank you for your order. Your payment has been received and we'll confirm the order shortly.",
        OrderNotificationEvent.Confirmed => "Good news: your order is confirmed and our team is preparing it now.",
        OrderNotificationEvent.Shipped => "Your order has left our studio and is on its way to you" + Courier(order) + ".",
        OrderNotificationEvent.Delivered => "Your order has been delivered. We hope you love it, and thank you for choosing Bin Rahat.",
        _ => "There's an update on your order."
    };

    public static string EmailHtml(OrderDetailDto order, OrderNotificationEvent e, string trackUrl, string? helpPhone)
    {
        static string H(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);
        const string serif = "'Cormorant Garamond',Georgia,'Times New Roman',serif";
        const string sans = "'Jost','Helvetica Neue',Arial,sans-serif";

        var rows = new StringBuilder();
        foreach (var line in order.Lines)
        {
            rows.Append($"""
                <tr>
                  <td style="padding:12px 0;border-bottom:1px solid #E3DACB;font-family:{sans};font-size:14px;color:#292725">
                    {H(line.ProductName)}{(string.IsNullOrWhiteSpace(line.VariantTitle) ? "" : $"<br><span style=\"color:#6B635A;font-size:13px\">{H(line.VariantTitle)}</span>")}
                  </td>
                  <td style="padding:12px 0;border-bottom:1px solid #E3DACB;font-family:{sans};font-size:14px;color:#6B635A;text-align:center">× {line.Quantity}</td>
                  <td style="padding:12px 0;border-bottom:1px solid #E3DACB;font-family:{sans};font-size:14px;color:#1C1A18;text-align:right">{MoneyFormatter.Format(line.LineTotal)}</td>
                </tr>
                """);
        }

        string TotalRow(string label, string value, bool strong = false) => $"""
            <tr>
              <td colspan="2" style="padding:6px 0;font-family:{sans};font-size:{(strong ? 16 : 14)}px;color:{(strong ? "#1C1A18" : "#6B635A")}">{label}</td>
              <td style="padding:6px 0;font-family:{sans};font-size:{(strong ? 16 : 14)}px;color:#1C1A18;text-align:right;{(strong ? "font-weight:600" : "")}">{value}</td>
            </tr>
            """;

        var totals = new StringBuilder()
            .Append(TotalRow("Subtotal", MoneyFormatter.Format(order.Subtotal)));
        if (order.DiscountTotal > 0)
            totals.Append(TotalRow($"Discount{(order.DiscountCodeText is null ? "" : $" ({H(order.DiscountCodeText)})")}", "− " + MoneyFormatter.Format(order.DiscountTotal)));
        totals.Append(TotalRow("Delivery", order.ShippingFee == 0 ? "Free" : MoneyFormatter.Format(order.ShippingFee)))
              .Append(TotalRow("Total", MoneyFormatter.Format(order.GrandTotal), strong: true));

        var payment = order.PaymentMethod switch
        {
            PaymentMethod.CashOnDelivery => "Cash on delivery",
            PaymentMethod.JazzCash => "JazzCash",
            PaymentMethod.Easypaisa => "Easypaisa",
            _ => order.PaymentMethod.ToString()
        };
        var address = string.Join("<br>", new[]
        {
            order.ShippingFullName, order.ShippingAddressLine1, order.ShippingAddressLine2,
            string.Join(", ", new[] { order.ShippingCity, order.ShippingProvince, order.ShippingPostalCode }.Where(s => !string.IsNullOrWhiteSpace(s))),
            PhoneNumberHelper.ToLocalDisplay(order.ShippingPhone)
        }.Where(s => !string.IsNullOrWhiteSpace(s)).Select(H));

        return $"""
            <!doctype html>
            <html><body style="margin:0;padding:0;background:#F5F0E8">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background:#F5F0E8;padding:32px 12px">
              <tr><td align="center">
                <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="max-width:600px;background:#FFFFFF;border:1px solid #E3DACB">
                  <tr><td style="background:#1C1A18;padding:28px 32px;text-align:center">
                    <div style="font-family:{serif};font-size:28px;letter-spacing:.18em;color:#B38F55">BIN RAHAT</div>
                  </td></tr>
                  <tr><td style="padding:36px 32px 8px">
                    <div style="font-family:{sans};font-size:12px;letter-spacing:.24em;text-transform:uppercase;color:#7A5B30">Order {H(order.OrderNumber)}</div>
                    <h1 style="margin:10px 0 14px;font-family:{serif};font-weight:500;font-size:30px;line-height:1.15;color:#1C1A18">{H(Subject(order, e))}</h1>
                    <p style="margin:0;font-family:{sans};font-size:15px;line-height:1.65;color:#292725">Dear {H(order.CustomerName)},<br>{H(Intro(order, e))}</p>
                  </td></tr>
                  <tr><td style="padding:24px 32px 0">
                    <table role="presentation" width="100%" cellpadding="0" cellspacing="0">{rows}{totals}</table>
                  </td></tr>
                  <tr><td style="padding:24px 32px 0">
                    <table role="presentation" width="100%" cellpadding="0" cellspacing="0"><tr>
                      <td valign="top" style="width:50%;padding-right:12px;font-family:{sans};font-size:14px;line-height:1.6;color:#292725">
                        <div style="font-size:11px;letter-spacing:.18em;text-transform:uppercase;color:#6B635A;margin-bottom:6px">Delivering to</div>{address}
                      </td>
                      <td valign="top" style="width:50%;font-family:{sans};font-size:14px;line-height:1.6;color:#292725">
                        <div style="font-size:11px;letter-spacing:.18em;text-transform:uppercase;color:#6B635A;margin-bottom:6px">Payment</div>{payment}
                      </td>
                    </tr></table>
                  </td></tr>
                  <tr><td align="center" style="padding:32px">
                    <a href="{H(trackUrl)}" style="display:inline-block;background:#1C1A18;color:#FFF8EE;font-family:{sans};font-size:13px;letter-spacing:.16em;text-transform:uppercase;text-decoration:none;padding:15px 32px;border-radius:999px">Track your order</a>
                  </td></tr>
                  <tr><td style="padding:20px 32px;border-top:1px solid #E3DACB;font-family:{sans};font-size:13px;color:#6B635A;text-align:center">
                    Questions? Reply to this email{(string.IsNullOrWhiteSpace(helpPhone) ? "" : $" or call {H(helpPhone)}")}.<br>Bin Rahat · Prices in PKR
                  </td></tr>
                </table>
              </td></tr>
            </table>
            </body></html>
            """;
    }
}
