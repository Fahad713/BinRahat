using BinRahat.Web.Models.DTOs.Address;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Cart;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.ViewModels.Checkout;
using BinRahat.Web.Services.Common;

namespace BinRahat.Web.Mapping;

/// <summary>
/// Checkout pages: the form ViewModel → <see cref="PlaceOrderDto"/>, the checkout summary → page ViewModels,
/// the COD code page, the auto-post payment forms and the development payment simulator.
/// </summary>
public class CheckoutViewProfile : Profile
{
    /// <summary>Mapping option (Items key): which <see cref="AutoPostKind"/> an auto-post page is.</summary>
    public const string AutoPostKindItem = "AutoPostKind";
    /// <summary>Mapping option (Items key): true when the customer pressed "Send a new code".</summary>
    public const string ResendItem = "Resend";

    public const string CartUrl = "/cart";
    public const string CheckoutUrl = "/checkout";
    public const string TrackOrderUrl = "/track-order";
    public const string FreeDeliveryText = "Free";

    public CheckoutViewProfile()
    {
        // ---------- Form → order ----------
        CreateMap<CheckoutFormViewModel, PlaceOrderDto>()
            .ForMember(d => d.PaymentMethod, o => o.MapFrom(s => s.PaymentMethod ?? PaymentMethod.CashOnDelivery));

        // ---------- Checkout page ----------
        CreateMap<CheckoutSummaryDto, CheckoutFormViewModel>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName ?? string.Empty))
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.Phone ?? string.Empty))
            .ForMember(d => d.PaymentMethod, o => o.MapFrom(s => s.PaymentMethods.Count > 0 ? s.PaymentMethods[0].Method : (PaymentMethod?)null))
            .ForMember(d => d.AddressLine1, o => o.Ignore())
            .ForMember(d => d.AddressLine2, o => o.Ignore())
            .ForMember(d => d.City, o => o.Ignore())
            .ForMember(d => d.Province, o => o.Ignore())
            .ForMember(d => d.PostalCode, o => o.Ignore())
            .ForMember(d => d.CustomerNote, o => o.Ignore());

        // A signed-in customer's default address fills in the delivery part of the form.
        CreateMap<AddressDto, CheckoutFormViewModel>(MemberList.None)
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName))
            .ForMember(d => d.Phone, o => o.MapFrom(s => PhoneNumberHelper.ToLocalDisplay(s.Phone)))
            .ForMember(d => d.AddressLine1, o => o.MapFrom(s => s.AddressLine1))
            .ForMember(d => d.AddressLine2, o => o.MapFrom(s => s.AddressLine2))
            .ForMember(d => d.City, o => o.MapFrom(s => s.City))
            .ForMember(d => d.Province, o => o.MapFrom(s => s.Province))
            .ForMember(d => d.PostalCode, o => o.MapFrom(s => s.PostalCode));

        CreateMap<CheckoutSummaryDto, CheckoutPageViewModel>()
            .ForMember(d => d.Form, o => o.MapFrom(s => s))
            .ForMember(d => d.Summary, o => o.MapFrom(s => s.Cart));

        CreateMap<CartDto, CheckoutSummaryViewModel>()
            .ForMember(d => d.SubtotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.Subtotal)))
            .ForMember(d => d.HasDiscount, o => o.MapFrom(s => s.DiscountTotal > 0))
            .ForMember(d => d.DiscountText, o => o.MapFrom(s => s.DiscountTotal > 0 ? "- " + MoneyFormatter.Format(s.DiscountTotal) : null))
            .ForMember(d => d.IsFreeDelivery, o => o.MapFrom(s => s.ShippingFee <= 0))
            .ForMember(d => d.DeliveryText, o => o.MapFrom(s => DeliveryText(s.ShippingFee)))
            .ForMember(d => d.FreeDeliveryHint, o => o.MapFrom(s => FreeDeliveryHint(s)))
            .ForMember(d => d.GrandTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.GrandTotal)))
            .ForMember(d => d.HasUnavailableLines, o => o.MapFrom(s => s.Lines.Any(l => !l.IsAvailable)));

        CreateMap<CartLineDto, CheckoutLineViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => CatalogViewProfile.ProductUrl(s.ProductSlug)))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.ImageUrl ?? CatalogViewProfile.PlaceholderImage))
            .ForMember(d => d.UnitPriceText, o => o.MapFrom(s => MoneyFormatter.Format(s.UnitPrice)))
            .ForMember(d => d.LineTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.LineTotal)));

        CreateMap<PaymentMethodOptionDto, PaymentMethodOptionViewModel>()
            .ForMember(d => d.Name, o => o.MapFrom(s => OrderDisplay.PaymentMethod(s.Method)))
            .ForMember(d => d.Description, o => o.MapFrom(s => PaymentDescription(s.Method)));

        // ---------- COD code page (order first, then the send result onto the same ViewModel) ----------
        CreateMap<OrderDetailDto, CodVerifyViewModel>()
            .ForMember(d => d.GrandTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.GrandTotal)))
            .ForMember(d => d.Code, o => o.Ignore())
            .ForMember(d => d.MaskedPhone, o => o.Ignore())
            .ForMember(d => d.ResendAfterSeconds, o => o.Ignore())
            .ForMember(d => d.Error, o => o.Ignore())
            .ForMember(d => d.Notice, o => o.Ignore())
            .ForMember(d => d.DevelopmentCode, o => o.Ignore());

        CreateMap<OtpSendResultDto, CodVerifyViewModel>()
            .ForMember(d => d.MaskedPhone, o => o.MapFrom(s => string.IsNullOrEmpty(s.MaskedPhone) ? null : s.MaskedPhone))
            .ForMember(d => d.Error, o => o.MapFrom((s, _, _, ctx) => OtpError(s, IsResend(ctx))))
            .ForMember(d => d.Notice, o => o.MapFrom((s, _, _, ctx) => s.Sent && IsResend(ctx) ? "We sent you a new code." : null))
            .ForMember(d => d.OrderNumber, o => o.Ignore())
            .ForMember(d => d.GrandTotalText, o => o.Ignore())
            .ForMember(d => d.Code, o => o.Ignore());

        // ---------- Online payment ----------
        CreateMap<PaymentInitiationResultDto, AutoPostFormViewModel>()
            .ForMember(d => d.Url, o => o.MapFrom(s => s.RedirectUrl ?? string.Empty))
            .ForMember(d => d.Fields, o => o.MapFrom(s => s.FormFields))
            .ForMember(d => d.ProviderName, o => o.MapFrom(s => OrderDisplay.PaymentMethod(s.Method)))
            .ForMember(d => d.Kind, o => o.MapFrom((_, _, _, ctx) => AutoPostKindOf(ctx)));

        // Problem page: the order says what the customer can do, the service result says what went wrong.
        CreateMap<OrderDetailDto, PaymentProblemViewModel>()
            .ForMember(d => d.CanRetry, o => o.MapFrom(s => s.AwaitingPayment))
            .ForMember(d => d.CanPayCash, o => o.MapFrom(s => s.AwaitingPayment))
            .ForMember(d => d.Message, o => o.Ignore());

        CreateMap<ServiceResult, PaymentProblemViewModel>()
            .ForMember(d => d.Message, o => o.MapFrom(s => s.Errors.Count > 0 ? s.Errors[0] : "The payment could not be started."))
            .ForMember(d => d.OrderNumber, o => o.Ignore())
            .ForMember(d => d.CanRetry, o => o.Ignore())
            .ForMember(d => d.CanPayCash, o => o.Ignore());

        CreateMap<PaymentReturnResultDto, PaymentProblemViewModel>()
            .ForMember(d => d.Message, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.Message) ? "We couldn't match this payment to an order." : s.Message))
            .ForMember(d => d.CanRetry, o => o.MapFrom(_ => false))
            .ForMember(d => d.CanPayCash, o => o.MapFrom(_ => false));

        // ---------- Development simulator ----------
        CreateMap<SimulatorRequestDto, PaymentSimulatorPageViewModel>()
            .ForMember(d => d.MethodName, o => o.MapFrom(s => OrderDisplay.PaymentMethod(s.Method)))
            .ForMember(d => d.OrderNumber, o => o.MapFrom(s => string.IsNullOrEmpty(s.OrderNumber) ? null : s.OrderNumber))
            .ForMember(d => d.AmountText, o => o.MapFrom(s => MoneyFormatter.Format(s.Amount)))
            .ForMember(d => d.CanAnswer, o => o.MapFrom(s => s.SignatureValid && s.ReturnUrlAllowed))
            .ForMember(d => d.AnswerUrl, o => o.MapFrom(s => SimulatorAnswerUrl(s.Method)));
    }

    // ---------- URLs ----------

    private static string Escape(string orderNumber) => Uri.EscapeDataString(orderNumber);
    public static string VerifyUrl(string orderNumber) => "/checkout/verify/" + Escape(orderNumber);
    public static string ResendUrl(string orderNumber) => VerifyUrl(orderNumber) + "/resend";
    public static string PayUrl(string orderNumber) => "/checkout/pay/" + Escape(orderNumber);
    public static string ChangeMethodUrl(string orderNumber) => PayUrl(orderNumber) + "/method";
    /// <summary>The confirmation page (built in the order slice).</summary>
    public static string ConfirmationUrl(string orderNumber) => "/order/confirmation/" + Escape(orderNumber);
    public static string SimulatorAnswerUrl(PaymentMethod method) => $"/payments/simulator/{method.ToString().ToLowerInvariant()}/answer";

    /// <summary>Where the customer goes after placing an order or switching method.</summary>
    public static string NextStepUrl(PlacedOrderDto placed) =>
        placed.RequiresOtp ? VerifyUrl(placed.OrderNumber)
        : placed.RequiresRedirect ? PayUrl(placed.OrderNumber)
        : ConfirmationUrl(placed.OrderNumber);

    // ---------- Text ----------

    public static string DeliveryText(decimal fee) => fee <= 0 ? FreeDeliveryText : MoneyFormatter.Format(fee);

    public static string? FreeDeliveryHint(CartDto cart) =>
        cart.ShippingFee > 0 && cart.FreeShippingAbove is not null && cart.AmountToFreeShipping > 0
            ? $"Add {MoneyFormatter.Format(cart.AmountToFreeShipping)} more for free delivery."
            : null;

    public static string PaymentDescription(PaymentMethod method) => method switch
    {
        PaymentMethod.CashOnDelivery => "Pay in cash when your order arrives. We'll text you a code to confirm the order.",
        PaymentMethod.JazzCash => "Pay from your JazzCash wallet. We'll take you to JazzCash to finish.",
        PaymentMethod.Easypaisa => "Pay from your Easypaisa account. We'll take you to Easypaisa to finish.",
        _ => "Pay securely online."
    };

    /// <summary>
    /// On the first view a repeat request is simply throttled (a code is already on its way), so it is not shown as a problem.
    /// After "Send a new code" the wait message is shown.
    /// </summary>
    private static string? OtpError(OtpSendResultDto s, bool resend)
    {
        if (string.IsNullOrEmpty(s.Error)) return null;
        var throttled = !s.Sent && s.ResendAfterSeconds > 0 && !string.IsNullOrEmpty(s.MaskedPhone);
        return throttled && !resend ? null : s.Error;
    }

    private static bool IsResend(ResolutionContext ctx) =>
        ctx.TryGetItems(out var items) && items.TryGetValue(ResendItem, out var value) && value is true;

    private static AutoPostKind AutoPostKindOf(ResolutionContext ctx) =>
        ctx.TryGetItems(out var items) && items.TryGetValue(AutoPostKindItem, out var value) && value is AutoPostKind kind
            ? kind
            : AutoPostKind.ToProvider;
}
