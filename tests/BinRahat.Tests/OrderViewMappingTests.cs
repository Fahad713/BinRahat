using BinRahat.Web.Mapping;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.ViewModels.Admin.Orders;
using BinRahat.Web.Models.ViewModels.Orders;

namespace BinRahat.Tests;

/// <summary>OrderViewProfile: order DTOs → confirmation, tracking and admin ViewModels.</summary>
public class OrderViewMappingTests
{
    private readonly AutoMapper.IMapper _mapper = TestHelpers.CreateMapper();

    private static readonly DateTime PlacedUtc = new(2026, 11, 28, 14, 45, 0, DateTimeKind.Utc); // 7:45 pm in Pakistan

    private static OrderDetailDto Order(OrderStatus status = OrderStatus.Pending, PaymentMethod method = PaymentMethod.CashOnDelivery, bool verified = true) => new()
    {
        Id = 7,
        OrderNumber = "BR2611281234",
        CustomerName = "Ayesha Khan",
        Email = "ayesha@example.com",
        Phone = "923001234567",
        IsPhoneVerified = verified,
        ShippingFullName = "Ayesha Khan",
        ShippingPhone = "923001234567",
        ShippingAddressLine1 = "House 12, Street 4",
        ShippingCity = "Lahore",
        ShippingProvince = "Punjab",
        ShippingPostalCode = "54000",
        Subtotal = 42900m,
        DiscountTotal = 0m,
        ShippingFee = 0m,
        GrandTotal = 42900m,
        Status = status,
        PaymentMethod = method,
        PaymentStatus = PaymentStatus.Unpaid,
        PlacedAt = PlacedUtc,
        Lines =
        [
            new OrderLineDto { ProductName = "Leather watch", VariantTitle = "Brown", Sku = "W-1", ImageUrl = null, UnitPrice = 21450m, Quantity = 2, LineTotal = 42900m }
        ],
        History = [new OrderHistoryDto { Status = OrderStatus.Pending, CreatedAt = PlacedUtc }]
    };

    [Fact]
    public void Pakistan_time_is_utc_plus_five_with_lowercase_am_pm()
    {
        Assert.Equal("28 Nov 2026, 7:45 pm", OrderViewProfile.DateText(PlacedUtc));
        Assert.Equal("29 Nov 2026, 12:30 am", OrderViewProfile.DateText(new DateTime(2026, 11, 28, 19, 30, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public void Confirmation_shows_money_dates_labels_and_links()
    {
        var vm = _mapper.Map<OrderConfirmationViewModel>(Order());

        Assert.Equal("BR2611281234", vm.OrderNumber);
        Assert.Equal("Ayesha", vm.FirstName);
        Assert.Equal("28 Nov 2026, 7:45 pm", vm.PlacedAtText);
        Assert.Equal("Rs 42,900", vm.GrandTotalText);
        Assert.Equal("Rs 42,900", vm.SubtotalText);
        Assert.Equal("Free", vm.ShippingText);
        Assert.False(vm.HasDiscount);
        Assert.Equal("Order placed", vm.StatusText);
        Assert.Equal("warn", vm.StatusTone);
        Assert.Equal("Cash on delivery", vm.PaymentMethodText);
        Assert.Equal("Not paid yet", vm.PaymentStatusText);
        Assert.Equal("0300 1234567", vm.ShippingPhoneText);
        Assert.Equal(["House 12, Street 4", "Lahore, Punjab 54000"], vm.AddressLines);
        Assert.Equal(2, vm.ItemCount);
        Assert.Equal("/checkout/verify/BR2611281234", vm.VerifyUrl);
        Assert.Equal("/checkout/pay/BR2611281234/method", vm.SwitchToCodUrl);
        Assert.Equal("/order/confirmation/BR2611281234/account", vm.Account.ActionUrl);
        Assert.Equal("ayesha@example.com", vm.Account.Email);

        var line = Assert.Single(vm.Lines);
        Assert.Equal(CatalogViewProfile.PlaceholderImage, line.ImageUrl);
        Assert.Equal("Rs 21,450", line.UnitPriceText);
        Assert.Equal("Rs 42,900", line.LineTotalText);
    }

    [Fact]
    public void Confirmation_flags_unverified_cod_and_unpaid_online_orders()
    {
        Assert.True(_mapper.Map<OrderConfirmationViewModel>(Order(verified: false)).AwaitingVerification);

        var online = _mapper.Map<OrderConfirmationViewModel>(Order(method: PaymentMethod.JazzCash));
        Assert.True(online.AwaitingPayment);
        Assert.False(online.AwaitingVerification);
        Assert.Equal("/checkout/pay/BR2611281234", online.PayUrl);
        Assert.Equal("warn", online.PaymentStatusTone);
    }

    [Fact]
    public void Discount_is_shown_as_a_saving()
    {
        var dto = Order();
        dto.DiscountTotal = 4290m;
        dto.DiscountCodeText = "WELCOME10";
        dto.ShippingFee = 250m;

        var vm = _mapper.Map<OrderConfirmationViewModel>(dto);

        Assert.True(vm.HasDiscount);
        Assert.Equal("-Rs 4,290", vm.DiscountText);
        Assert.Equal("WELCOME10", vm.DiscountCodeText);
        Assert.Equal("Rs 250", vm.ShippingText);
    }

    [Fact]
    public void Timeline_marks_steps_reached_with_their_dates()
    {
        var dto = Order(OrderStatus.Shipped);
        dto.History.Add(new OrderHistoryDto { Status = OrderStatus.Confirmed, CreatedAt = PlacedUtc.AddHours(2) });
        dto.History.Add(new OrderHistoryDto { Status = OrderStatus.Shipped, CreatedAt = PlacedUtc.AddDays(1) });
        dto.CourierName = "TCS";
        dto.TrackingNumber = "TCS123";

        var vm = _mapper.Map<TrackedOrderViewModel>(dto);

        Assert.Equal(["Order placed", "Confirmed", "Shipped", "Delivered"], vm.Timeline.Select(s => s.Label));
        Assert.Equal([true, true, true, false], vm.Timeline.Select(s => s.IsReached));
        Assert.Equal([false, false, true, false], vm.Timeline.Select(s => s.IsCurrent));
        Assert.Equal("28 Nov 2026, 9:45 pm", vm.Timeline[1].DateText);
        Assert.Equal("29 Nov 2026, 7:45 pm", vm.Timeline[2].DateText);
        Assert.Null(vm.Timeline[3].DateText);
        Assert.Equal("Shipped", vm.StatusText);
        Assert.Equal("info", vm.StatusTone);
        Assert.Equal("TCS123", vm.TrackingNumber);
        Assert.Equal("Lahore", vm.ShippingCity);
        Assert.Equal("Rs 42,900", vm.GrandTotalText);
    }

    [Fact]
    public void Being_prepared_counts_as_confirmed_on_the_journey()
    {
        var vm = _mapper.Map<TrackedOrderViewModel>(Order(OrderStatus.Processing));
        Assert.Equal([true, true, false, false], vm.Timeline.Select(s => s.IsReached));
        Assert.True(vm.Timeline[1].IsCurrent);
    }

    [Fact]
    public void Cancelled_order_keeps_the_steps_it_reached_with_none_current()
    {
        var dto = Order(OrderStatus.Cancelled);
        dto.History.Add(new OrderHistoryDto { Status = OrderStatus.Confirmed, CreatedAt = PlacedUtc.AddHours(1) });
        dto.History.Add(new OrderHistoryDto { Status = OrderStatus.Cancelled, CreatedAt = PlacedUtc.AddHours(3) });

        var vm = _mapper.Map<OrderConfirmationViewModel>(dto);

        Assert.True(vm.IsClosed);
        Assert.Equal("err", vm.StatusTone);
        Assert.Equal([true, true, false, false], vm.Timeline.Select(s => s.IsReached));
        Assert.DoesNotContain(vm.Timeline, s => s.IsCurrent);
    }

    [Fact]
    public void Admin_list_rows_filters_and_pager()
    {
        var page = new PagedResultDto<OrderSummaryDto>
        {
            Page = 2,
            PageSize = 20,
            TotalCount = 45,
            Items =
            [
                new OrderSummaryDto
                {
                    Id = 7, OrderNumber = "BR2611281234", CustomerName = "Ayesha Khan", Phone = "923001234567", ShippingCity = "Lahore",
                    GrandTotal = 42900m, Status = OrderStatus.Pending, PaymentMethod = PaymentMethod.CashOnDelivery,
                    PaymentStatus = PaymentStatus.Unpaid, IsPhoneVerified = false, ItemCount = 2, PlacedAt = PlacedUtc
                }
            ]
        };

        var vm = _mapper.Map<AdminOrderListViewModel>(page);
        _mapper.Map(new AdminOrderQueryModel { Page = 2, Status = OrderStatus.Pending, Q = " ayesha " }, vm);

        var row = Assert.Single(vm.Orders);
        Assert.True(row.NeedsCode);
        Assert.Equal("0300 1234567", row.PhoneText);
        Assert.Equal("tel:+923001234567", row.PhoneHref);
        Assert.Equal("Rs 42,900", row.GrandTotalText);
        Assert.Equal("/admin/orders/details/7", row.DetailsUrl);
        Assert.Equal("28 Nov 2026, 7:45 pm", row.PlacedAtText);

        Assert.Equal(2, vm.Page);
        Assert.Equal(3, vm.TotalPages);
        Assert.Equal("ayesha", vm.Search);
        Assert.Equal("/admin/orders?status=Pending", vm.ClearSearchUrl);
        Assert.Equal("All orders", vm.Filters[0].Label);
        Assert.Single(vm.Filters, f => f.IsOn && f.Label == "Order placed");
        Assert.Equal("/admin/orders?status=Pending&q=ayesha&page=3", vm.Pager.NextUrl);
        Assert.Equal("/admin/orders?status=Pending&q=ayesha", vm.Pager.PreviousUrl);
    }

    [Fact]
    public void Admin_details_prefills_the_next_status_and_maps_the_form_back()
    {
        var vm = _mapper.Map<AdminOrderDetailsViewModel>(Order(OrderStatus.Confirmed));

        Assert.Equal(7, vm.Form.OrderId);
        Assert.Equal(OrderStatus.Shipped, vm.Form.Status);
        Assert.DoesNotContain(vm.StatusOptions, o => o.Value == nameof(OrderStatus.Pending));
        Assert.Contains(vm.StatusOptions, o => o.Value == nameof(OrderStatus.Delivered) && o.Text == "Delivered");

        vm.Form.CourierName = "TCS";
        vm.Form.TrackingNumber = "TCS123";
        vm.Form.Note = "Packed with care";
        var dto = _mapper.Map<UpdateOrderStatusDto>(vm.Form);

        Assert.Equal(7, dto.OrderId);
        Assert.Equal(OrderStatus.Shipped, dto.Status);
        Assert.Equal("TCS", dto.CourierName);
        Assert.Equal("TCS123", dto.TrackingNumber);
        Assert.Equal("Packed with care", dto.Note);
    }
}
