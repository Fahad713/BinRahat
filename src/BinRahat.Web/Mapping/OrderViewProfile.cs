using System.Globalization;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.ViewModels.Admin.Orders;
using BinRahat.Web.Models.ViewModels.Orders;
using BinRahat.Web.Models.ViewModels.Shop;
using BinRahat.Web.Services.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BinRahat.Web.Mapping;

/// <summary>
/// Order DTOs → the confirmation, tracking and admin order ViewModels, and the admin status form → its DTO.
/// Dates are stored in UTC and shown in Pakistan time (UTC+5, no daylight saving).
/// </summary>
public class OrderViewProfile : Profile
{
    public const string AdminOrdersPath = "/admin/orders";
    private static readonly TimeSpan PakistanOffset = TimeSpan.FromHours(5);

    public OrderViewProfile()
    {
        // ---------- Shared pieces ----------
        CreateMap<OrderLineDto, OrderLineViewModel>()
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.ImageUrl) ? CatalogViewProfile.PlaceholderImage : s.ImageUrl))
            .ForMember(d => d.UnitPriceText, o => o.MapFrom(s => MoneyFormatter.Format(s.UnitPrice)))
            .ForMember(d => d.LineTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.LineTotal)));

        // ---------- Confirmation page ----------
        CreateMap<OrderDetailDto, OrderConfirmationViewModel>()
            .ForMember(d => d.PlacedAtText, o => o.MapFrom(s => DateText(s.PlacedAt)))
            .ForMember(d => d.FirstName, o => o.MapFrom(s => FirstName(s.CustomerName)))
            .ForMember(d => d.StatusText, o => o.MapFrom(s => OrderDisplay.Status(s.Status)))
            .ForMember(d => d.StatusTone, o => o.MapFrom(s => OrderDisplay.StatusTone(s.Status)))
            .ForMember(d => d.IsClosed, o => o.MapFrom(s => IsClosed(s.Status)))
            .ForMember(d => d.Timeline, o => o.MapFrom(s => Timeline(s)))
            .ForMember(d => d.ItemCount, o => o.MapFrom(s => s.Lines.Sum(l => l.Quantity)))
            .ForMember(d => d.SubtotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.Subtotal)))
            .ForMember(d => d.HasDiscount, o => o.MapFrom(s => s.DiscountTotal > 0))
            .ForMember(d => d.DiscountText, o => o.MapFrom(s => DiscountText(s.DiscountTotal)))
            .ForMember(d => d.ShippingText, o => o.MapFrom(s => ShippingText(s.ShippingFee)))
            .ForMember(d => d.GrandTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.GrandTotal)))
            .ForMember(d => d.ShippingPhoneText, o => o.MapFrom(s => PhoneNumberHelper.ToLocalDisplay(s.ShippingPhone)))
            .ForMember(d => d.AddressLines, o => o.MapFrom(s => AddressLines(s)))
            .ForMember(d => d.PaymentMethodText, o => o.MapFrom(s => OrderDisplay.PaymentMethod(s.PaymentMethod)))
            .ForMember(d => d.PaymentStatusText, o => o.MapFrom(s => OrderDisplay.PaymentStatus(s.PaymentStatus)))
            .ForMember(d => d.PaymentStatusTone, o => o.MapFrom(s => PaymentStatusTone(s.PaymentStatus, s.PaymentMethod)))
            .ForMember(d => d.IsCashOnDelivery, o => o.MapFrom(s => s.PaymentMethod == PaymentMethod.CashOnDelivery))
            .ForMember(d => d.VerifyUrl, o => o.MapFrom(s => "/checkout/verify/" + Uri.EscapeDataString(s.OrderNumber)))
            .ForMember(d => d.PayUrl, o => o.MapFrom(s => "/checkout/pay/" + Uri.EscapeDataString(s.OrderNumber)))
            .ForMember(d => d.SwitchToCodUrl, o => o.MapFrom(s => "/checkout/pay/" + Uri.EscapeDataString(s.OrderNumber) + "/method"))
            .ForMember(d => d.CreateAccountUrl, o => o.MapFrom(s => ConfirmationUrl(s.OrderNumber) + "/account"))
            .ForMember(d => d.TrackUrl, o => o.MapFrom(s => "/track-order?number=" + Uri.EscapeDataString(s.OrderNumber)))
            .ForMember(d => d.PaymentMessage, o => o.Ignore())
            .ForMember(d => d.ShowAccountOffer, o => o.Ignore())
            .ForMember(d => d.Account, o => o.Ignore())
            .AfterMap((s, d) => d.Account = new CreateAccountFromOrderViewModel { Email = s.Email, ActionUrl = d.CreateAccountUrl });

        // ---------- Track your order ----------
        CreateMap<OrderDetailDto, TrackedOrderViewModel>()
            .ForMember(d => d.PlacedAtText, o => o.MapFrom(s => DateText(s.PlacedAt)))
            .ForMember(d => d.StatusText, o => o.MapFrom(s => OrderDisplay.Status(s.Status)))
            .ForMember(d => d.StatusTone, o => o.MapFrom(s => OrderDisplay.StatusTone(s.Status)))
            .ForMember(d => d.IsClosed, o => o.MapFrom(s => IsClosed(s.Status)))
            .ForMember(d => d.Timeline, o => o.MapFrom(s => Timeline(s)))
            .ForMember(d => d.ItemCount, o => o.MapFrom(s => s.Lines.Sum(l => l.Quantity)))
            .ForMember(d => d.GrandTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.GrandTotal)))
            .ForMember(d => d.PaymentMethodText, o => o.MapFrom(s => OrderDisplay.PaymentMethod(s.PaymentMethod)))
            .ForMember(d => d.PaymentStatusText, o => o.MapFrom(s => OrderDisplay.PaymentStatus(s.PaymentStatus)))
            .ForMember(d => d.PaymentStatusTone, o => o.MapFrom(s => PaymentStatusTone(s.PaymentStatus, s.PaymentMethod)));

        // ---------- Admin: list ----------
        CreateMap<OrderSummaryDto, AdminOrderRowViewModel>()
            .ForMember(d => d.PlacedAtText, o => o.MapFrom(s => DateText(s.PlacedAt)))
            .ForMember(d => d.PhoneText, o => o.MapFrom(s => PhoneNumberHelper.ToLocalDisplay(s.Phone)))
            .ForMember(d => d.PhoneHref, o => o.MapFrom(s => PhoneHref(s.Phone)))
            .ForMember(d => d.GrandTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.GrandTotal)))
            .ForMember(d => d.PaymentMethodText, o => o.MapFrom(s => OrderDisplay.PaymentMethod(s.PaymentMethod)))
            .ForMember(d => d.PaymentStatusText, o => o.MapFrom(s => OrderDisplay.PaymentStatus(s.PaymentStatus)))
            .ForMember(d => d.PaymentStatusTone, o => o.MapFrom(s => PaymentStatusTone(s.PaymentStatus, s.PaymentMethod)))
            .ForMember(d => d.StatusText, o => o.MapFrom(s => OrderDisplay.Status(s.Status)))
            .ForMember(d => d.StatusTone, o => o.MapFrom(s => OrderDisplay.StatusTone(s.Status)))
            .ForMember(d => d.NeedsCode, o => o.MapFrom(s => s.PaymentMethod == PaymentMethod.CashOnDelivery && !s.IsPhoneVerified))
            .ForMember(d => d.DetailsUrl, o => o.MapFrom(s => AdminDetailsUrl(s.Id)));

        // Step 1: the rows and counts.
        CreateMap<PagedResultDto<OrderSummaryDto>, AdminOrderListViewModel>()
            .ForMember(d => d.Orders, o => o.MapFrom(s => s.Items))
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.Search, o => o.Ignore())
            .ForMember(d => d.Method, o => o.Ignore())
            .ForMember(d => d.From, o => o.Ignore())
            .ForMember(d => d.To, o => o.Ignore())
            .ForMember(d => d.MethodOptions, o => o.Ignore())
            .ForMember(d => d.Filters, o => o.Ignore())
            .ForMember(d => d.ClearSearchUrl, o => o.Ignore())
            .ForMember(d => d.Pager, o => o.Ignore());

        // Step 2 (onto the same ViewModel): what was filtered, the status chips and the page links.
        CreateMap<AdminOrderQueryModel, AdminOrderListViewModel>()
            .ForMember(d => d.Search, o => o.MapFrom(s => CleanSearch(s.Q)))
            .ForMember(d => d.Orders, o => o.Ignore())
            .ForMember(d => d.TotalCount, o => o.Ignore())
            .ForMember(d => d.FirstItem, o => o.Ignore())
            .ForMember(d => d.LastItem, o => o.Ignore())
            .ForMember(d => d.Page, o => o.Ignore())
            .ForMember(d => d.TotalPages, o => o.Ignore())
            .ForMember(d => d.Filters, o => o.Ignore())
            .ForMember(d => d.ClearSearchUrl, o => o.Ignore())
            .ForMember(d => d.Pager, o => o.Ignore())
            .ForMember(d => d.MethodOptions, o => o.Ignore())
            .AfterMap((_, d) =>
            {
                d.Filters = StatusFilters(d.Status, d.Search, d.Method, d.From, d.To);
                d.ClearSearchUrl = AdminListUrl(d.Status, null);
                d.Pager = PagerViewModel.Create(d.Page, d.TotalPages, n => AdminListUrl(d.Status, d.Search, n, d.Method, d.From, d.To));
                d.MethodOptions = Enum.GetValues<PaymentMethod>()
                    .Select(m => new SelectListItem(OrderDisplay.PaymentMethod(m), m.ToString(), m == d.Method)).ToList();
            });

        // ---------- Admin: one order ----------
        CreateMap<OrderHistoryDto, AdminOrderHistoryViewModel>()
            .ForMember(d => d.StatusText, o => o.MapFrom(s => OrderDisplay.Status(s.Status)))
            .ForMember(d => d.StatusTone, o => o.MapFrom(s => OrderDisplay.StatusTone(s.Status)))
            .ForMember(d => d.DateText, o => o.MapFrom(s => DateText(s.CreatedAt)));

        CreateMap<OrderDetailDto, UpdateOrderStatusViewModel>()
            .ForMember(d => d.OrderId, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.Status, o => o.MapFrom(s => SuggestedNextStatus(s.Status)))
            .ForMember(d => d.Note, o => o.Ignore());

        CreateMap<UpdateOrderStatusViewModel, UpdateOrderStatusDto>();

        CreateMap<OrderDetailDto, AdminOrderDetailsViewModel>()
            .ForMember(d => d.PlacedAtText, o => o.MapFrom(s => DateText(s.PlacedAt)))
            .ForMember(d => d.StatusText, o => o.MapFrom(s => OrderDisplay.Status(s.Status)))
            .ForMember(d => d.StatusTone, o => o.MapFrom(s => OrderDisplay.StatusTone(s.Status)))
            .ForMember(d => d.IsClosed, o => o.MapFrom(s => IsClosed(s.Status)))
            .ForMember(d => d.NeedsCode, o => o.MapFrom(s => s.PaymentMethod == PaymentMethod.CashOnDelivery && !s.IsPhoneVerified))
            .ForMember(d => d.HasAccount, o => o.MapFrom(s => s.UserId != null))
            .ForMember(d => d.CanMarkPaid, o => o.MapFrom(s => s.PaymentMethod == PaymentMethod.CashOnDelivery
                && s.PaymentStatus != PaymentStatus.Paid && !IsClosed(s.Status) && (s.Status != OrderStatus.Pending || s.IsPhoneVerified)))
            .ForMember(d => d.PhoneText, o => o.MapFrom(s => PhoneNumberHelper.ToLocalDisplay(s.Phone)))
            .ForMember(d => d.PhoneHref, o => o.MapFrom(s => PhoneHref(s.Phone)))
            .ForMember(d => d.ShippingPhoneText, o => o.MapFrom(s => PhoneNumberHelper.ToLocalDisplay(s.ShippingPhone)))
            .ForMember(d => d.AddressLines, o => o.MapFrom(s => AddressLines(s)))
            .ForMember(d => d.SubtotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.Subtotal)))
            .ForMember(d => d.HasDiscount, o => o.MapFrom(s => s.DiscountTotal > 0))
            .ForMember(d => d.DiscountText, o => o.MapFrom(s => DiscountText(s.DiscountTotal)))
            .ForMember(d => d.ShippingText, o => o.MapFrom(s => ShippingText(s.ShippingFee)))
            .ForMember(d => d.GrandTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.GrandTotal)))
            .ForMember(d => d.PaymentMethodText, o => o.MapFrom(s => OrderDisplay.PaymentMethod(s.PaymentMethod)))
            .ForMember(d => d.PaymentStatusText, o => o.MapFrom(s => OrderDisplay.PaymentStatus(s.PaymentStatus)))
            .ForMember(d => d.PaymentStatusTone, o => o.MapFrom(s => PaymentStatusTone(s.PaymentStatus, s.PaymentMethod)))
            .ForMember(d => d.History, o => o.MapFrom(s => s.History.OrderByDescending(h => h.CreatedAt)))
            .ForMember(d => d.Form, o => o.MapFrom(s => s))
            .ForMember(d => d.StatusOptions, o => o.MapFrom(_ => StatusOptions()));
    }

    // ---------- Text helpers ----------

    /// <summary>A UTC time shown in Pakistan time, e.g. "28 Nov 2026, 7:45 pm".</summary>
    public static string DateText(DateTime utc)
    {
        var asUtc = utc.Kind == DateTimeKind.Local ? utc.ToUniversalTime() : DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        var local = asUtc + PakistanOffset;
        return local.ToString("d MMM yyyy, h:mm", CultureInfo.InvariantCulture) + (local.Hour < 12 ? " am" : " pm");
    }

    public static string ConfirmationUrl(string orderNumber) => "/order/confirmation/" + Uri.EscapeDataString(orderNumber);

    public static string AdminDetailsUrl(int id) => $"{AdminOrdersPath}/details/{id}";

    public static string AdminListUrl(OrderStatus? status, string? search, int page = 1,
        PaymentMethod? method = null, DateOnly? from = null, DateOnly? to = null)
    {
        var query = new List<string>();
        if (status is OrderStatus s) query.Add("status=" + s);
        if (!string.IsNullOrWhiteSpace(search)) query.Add("q=" + Uri.EscapeDataString(search));
        if (method is PaymentMethod m) query.Add("method=" + m);
        if (from is DateOnly f) query.Add("from=" + f.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (to is DateOnly t) query.Add("to=" + t.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (page > 1) query.Add("page=" + page);
        return query.Count == 0 ? AdminOrdersPath : AdminOrdersPath + "?" + string.Join("&", query);
    }

    /// <summary>Tag tone for the payment status (cash on delivery that is not paid yet is normal, so it stays neutral).</summary>
    public static string PaymentStatusTone(PaymentStatus status, PaymentMethod method) => status switch
    {
        PaymentStatus.Paid => "ok",
        PaymentStatus.Failed => "err",
        PaymentStatus.Refunded => "mute",
        PaymentStatus.Unpaid when method == PaymentMethod.CashOnDelivery => "mute",
        _ => "warn"
    };

    /// <summary>tel: link for a stored 923XXXXXXXXX number.</summary>
    public static string PhoneHref(string phone)
    {
        var digits = new string((phone ?? string.Empty).Where(char.IsDigit).ToArray());
        return digits.Length == 0 ? string.Empty : "tel:+" + digits;
    }

    private static bool IsClosed(OrderStatus status) => status is OrderStatus.Cancelled or OrderStatus.Returned;

    private static string FirstName(string fullName)
    {
        var trimmed = (fullName ?? string.Empty).Trim();
        var space = trimmed.IndexOf(' ');
        return space > 0 ? trimmed[..space] : trimmed;
    }

    private static string DiscountText(decimal discount) => discount > 0 ? "-" + MoneyFormatter.Format(discount) : MoneyFormatter.Format(0m);

    private static string ShippingText(decimal fee) => fee <= 0 ? "Free" : MoneyFormatter.Format(fee);

    private static List<string> AddressLines(OrderDetailDto s)
    {
        var lines = new List<string> { s.ShippingAddressLine1 };
        if (!string.IsNullOrWhiteSpace(s.ShippingAddressLine2)) lines.Add(s.ShippingAddressLine2!);

        var city = s.ShippingCity;
        if (!string.IsNullOrWhiteSpace(s.ShippingProvince)) city += ", " + s.ShippingProvince;
        if (!string.IsNullOrWhiteSpace(s.ShippingPostalCode)) city += " " + s.ShippingPostalCode;
        lines.Add(city);
        return lines.Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
    }

    private static string? CleanSearch(string? q)
    {
        var clean = q?.Trim();
        if (string.IsNullOrEmpty(clean)) return null;
        return clean.Length > 80 ? clean[..80] : clean;
    }

    // ---------- Journey ----------

    /// <summary>Position on the journey: placed 0, confirmed (or being prepared) 1, shipped 2, delivered 3; -1 for closed orders.</summary>
    private static int JourneyRank(OrderStatus status) => status switch
    {
        OrderStatus.Pending => 0,
        OrderStatus.Confirmed or OrderStatus.Processing => 1,
        OrderStatus.Shipped => 2,
        OrderStatus.Delivered => 3,
        _ => -1
    };

    /// <summary>
    /// The four journey steps with the date each was reached. A cancelled or returned order shows the
    /// steps it reached before it closed, with none of them marked current.
    /// </summary>
    public static List<OrderTimelineStepViewModel> Timeline(OrderDetailDto order)
    {
        var closed = IsClosed(order.Status);
        var reached = closed
            ? order.History.Select(h => JourneyRank(h.Status)).DefaultIfEmpty(0).Max()
            : JourneyRank(order.Status);
        reached = Math.Max(reached, 0);

        var steps = new List<OrderTimelineStepViewModel>();
        for (var i = 0; i < OrderDisplay.Journey.Length; i++)
        {
            var status = OrderDisplay.Journey[i];
            var isReached = i <= reached;
            DateTime? at = status == OrderStatus.Pending
                ? order.PlacedAt
                : order.History.Where(h => JourneyRank(h.Status) == i).OrderBy(h => h.CreatedAt).Select(h => (DateTime?)h.CreatedAt).FirstOrDefault();

            steps.Add(new OrderTimelineStepViewModel
            {
                Label = OrderDisplay.Status(status),
                DateText = isReached && at is DateTime when ? DateText(when) : null,
                IsReached = isReached,
                IsCurrent = isReached && i == reached && !closed
            });
        }
        return steps;
    }

    // ---------- Admin form ----------

    /// <summary>The status the owner most likely wants next, pre-selected in the form.</summary>
    private static OrderStatus SuggestedNextStatus(OrderStatus status) => status switch
    {
        OrderStatus.Pending => OrderStatus.Confirmed,
        OrderStatus.Confirmed or OrderStatus.Processing => OrderStatus.Shipped,
        OrderStatus.Shipped => OrderStatus.Delivered,
        _ => status
    };

    private static List<SelectListItem> StatusOptions() =>
        Enum.GetValues<OrderStatus>()
            .Where(s => s != OrderStatus.Pending)
            .Select(s => new SelectListItem { Value = s.ToString(), Text = OrderDisplay.Status(s) })
            .ToList();

    private static List<AdminOrderFilterViewModel> StatusFilters(OrderStatus? current, string? search, PaymentMethod? method, DateOnly? from, DateOnly? to)
    {
        var chips = new List<AdminOrderFilterViewModel>
        {
            new() { Label = "All orders", Url = AdminListUrl(null, search, 1, method, from, to), IsOn = current is null }
        };
        chips.AddRange(Enum.GetValues<OrderStatus>().Select(s => new AdminOrderFilterViewModel
        {
            Label = OrderDisplay.Status(s),
            Url = AdminListUrl(s, search, 1, method, from, to),
            IsOn = current == s
        }));
        return chips;
    }
}
