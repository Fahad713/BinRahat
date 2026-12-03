using System.ComponentModel.DataAnnotations;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.ViewModels.Orders;
using BinRahat.Web.Models.ViewModels.Shop;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BinRahat.Web.Models.ViewModels.Admin.Orders;

/// <summary>Query string of /admin/orders: ?status=Shipped&amp;q=ali&amp;page=2.</summary>
public class AdminOrderQueryModel
{
    public int Page { get; set; } = 1;
    public OrderStatus? Status { get; set; }
    public string? Q { get; set; }
    public PaymentMethod? Method { get; set; }
    /// <summary>First day to include (Pakistan date).</summary>
    public DateOnly? From { get; set; }
    /// <summary>Last day to include (Pakistan date).</summary>
    public DateOnly? To { get; set; }
}

/// <summary>The admin orders list.</summary>
public class AdminOrderListViewModel
{
    public List<AdminOrderRowViewModel> Orders { get; set; } = [];
    public int TotalCount { get; set; }
    public int FirstItem { get; set; }
    public int LastItem { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }

    public OrderStatus? Status { get; set; }
    public string? Search { get; set; }
    public PaymentMethod? Method { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public List<SelectListItem> MethodOptions { get; set; } = [];
    public List<AdminOrderFilterViewModel> Filters { get; set; } = [];
    /// <summary>The list with the same status filter but no search.</summary>
    public string ClearSearchUrl { get; set; } = string.Empty;
    public PagerViewModel Pager { get; set; } = new();
}

/// <summary>A status filter chip.</summary>
public class AdminOrderFilterViewModel
{
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsOn { get; set; }
}

public class AdminOrderRowViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string PlacedAtText { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string PhoneText { get; set; } = string.Empty;
    /// <summary>tel: link, e.g. tel:+923001234567.</summary>
    public string PhoneHref { get; set; } = string.Empty;
    public string ShippingCity { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public string GrandTotalText { get; set; } = string.Empty;
    public string PaymentMethodText { get; set; } = string.Empty;
    public string PaymentStatusText { get; set; } = string.Empty;
    public string PaymentStatusTone { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string StatusTone { get; set; } = string.Empty;
    /// <summary>Cash on delivery whose text-message code was never entered.</summary>
    public bool NeedsCode { get; set; }
    public string DetailsUrl { get; set; } = string.Empty;
}

/// <summary>One order in the admin, with the status update form.</summary>
public class AdminOrderDetailsViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string PlacedAtText { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string StatusTone { get; set; } = string.Empty;
    public bool IsClosed { get; set; }
    public bool NeedsCode { get; set; }
    public bool HasAccount { get; set; }
    public string? UserId { get; set; }
    /// <summary>Cash on delivery, not cancelled and not yet marked paid.</summary>
    public bool CanMarkPaid { get; set; }

    public string CustomerName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string PhoneText { get; set; } = string.Empty;
    public string PhoneHref { get; set; } = string.Empty;
    public string ShippingFullName { get; set; } = string.Empty;
    public string ShippingPhoneText { get; set; } = string.Empty;
    public List<string> AddressLines { get; set; } = [];
    public string? CustomerNote { get; set; }

    public List<OrderLineViewModel> Lines { get; set; } = [];
    public string SubtotalText { get; set; } = string.Empty;
    public bool HasDiscount { get; set; }
    public string DiscountText { get; set; } = string.Empty;
    public string? DiscountCodeText { get; set; }
    public string ShippingText { get; set; } = string.Empty;
    public string GrandTotalText { get; set; } = string.Empty;

    public string PaymentMethodText { get; set; } = string.Empty;
    public string PaymentStatusText { get; set; } = string.Empty;
    public string PaymentStatusTone { get; set; } = string.Empty;
    public string? CourierName { get; set; }
    public string? TrackingNumber { get; set; }

    public List<AdminOrderHistoryViewModel> History { get; set; } = [];
    public List<SelectListItem> StatusOptions { get; set; } = [];
    public UpdateOrderStatusViewModel Form { get; set; } = new();
}

public class AdminOrderHistoryViewModel
{
    public string StatusText { get; set; } = string.Empty;
    public string StatusTone { get; set; } = string.Empty;
    public string? Note { get; set; }
    public string DateText { get; set; } = string.Empty;
    /// <summary>Whether the email / text went out. Null until the history DTO carries it.</summary>
    public bool? CustomerNotified { get; set; }
}

/// <summary>The admin "update status" form.</summary>
public class UpdateOrderStatusViewModel
{
    [Required]
    public int OrderId { get; set; }

    [Required(ErrorMessage = "Please choose a status.")]
    [Display(Name = "New status")]
    public OrderStatus Status { get; set; }

    [StringLength(100, ErrorMessage = "Keep the courier name under 100 characters.")]
    [Display(Name = "Courier")]
    public string? CourierName { get; set; }

    [StringLength(100, ErrorMessage = "Keep the tracking number under 100 characters.")]
    [Display(Name = "Tracking number")]
    public string? TrackingNumber { get; set; }

    [StringLength(500, ErrorMessage = "Keep the note under 500 characters.")]
    [Display(Name = "Internal note")]
    public string? Note { get; set; }
}

/// <summary>The store details printed at the top of an invoice.</summary>
public class InvoiceStoreViewModel
{
    public string StoreName { get; set; } = string.Empty;
    public List<string> ContactLines { get; set; } = [];
}

/// <summary>A printable invoice / packing slip for one order.</summary>
public class AdminInvoiceViewModel
{
    public AdminOrderDetailsViewModel Order { get; set; } = new();
    public InvoiceStoreViewModel Store { get; set; } = new();
    public string PrintedAtText { get; set; } = string.Empty;
}
