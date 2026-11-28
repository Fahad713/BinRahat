using System.ComponentModel.DataAnnotations;
using BinRahat.Web.Mapping;
using BinRahat.Web.Models.DTOs.Cart;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.ViewModels.Checkout;

namespace BinRahat.Tests;

/// <summary>CheckoutViewProfile: checkout form → PlaceOrderDto, summary DTOs → page ViewModels with money text.</summary>
public class CheckoutViewMappingTests
{
    private readonly AutoMapper.IMapper mapper = TestHelpers.CreateMapper();

    private static CartDto Cart(decimal shipping = 250, decimal amountToFree = 3000, decimal discount = 0) => new()
    {
        Lines =
        [
            new CartLineDto
            {
                ProductName = "Heritage Watch", ProductSlug = "heritage-watch", VariantTitle = "Black", ImageUrl = null,
                UnitPrice = 21450, Quantity = 2, LineTotal = 42900, IsAvailable = true
            }
        ],
        ItemCount = 2,
        Subtotal = 42900,
        DiscountCode = discount > 0 ? "WELCOME10" : null,
        DiscountTotal = discount,
        ShippingFee = shipping,
        FreeShippingAbove = 5000,
        AmountToFreeShipping = amountToFree,
        GrandTotal = 42900 - discount + shipping
    };

    [Fact]
    public void Checkout_form_maps_to_PlaceOrderDto()
    {
        var form = new CheckoutFormViewModel
        {
            FullName = "Ayesha Khan", Phone = "0300 1234567", Email = "ayesha@example.com",
            AddressLine1 = "12 Mall Road", AddressLine2 = "Near the clock tower", City = "Lahore", Province = "Punjab",
            PostalCode = "54000", CustomerNote = "Call before coming", PaymentMethod = PaymentMethod.JazzCash
        };

        var dto = mapper.Map<PlaceOrderDto>(form);

        Assert.Equal("Ayesha Khan", dto.FullName);
        Assert.Equal("0300 1234567", dto.Phone);
        Assert.Equal("ayesha@example.com", dto.Email);
        Assert.Equal("12 Mall Road", dto.AddressLine1);
        Assert.Equal("Near the clock tower", dto.AddressLine2);
        Assert.Equal("Lahore", dto.City);
        Assert.Equal("Punjab", dto.Province);
        Assert.Equal("54000", dto.PostalCode);
        Assert.Equal("Call before coming", dto.CustomerNote);
        Assert.Equal(PaymentMethod.JazzCash, dto.PaymentMethod);
    }

    [Theory]
    [InlineData("0300 1234567", true)]
    [InlineData("+92 300 1234567", true)]
    [InlineData("03001234567", true)]
    [InlineData("042 111 222", false)]
    public void Checkout_form_checks_the_mobile_number(string phone, bool valid)
    {
        var form = new CheckoutFormViewModel
        {
            FullName = "Ayesha", Phone = phone, AddressLine1 = "12 Mall Road", City = "Lahore", Province = "Punjab",
            PaymentMethod = PaymentMethod.CashOnDelivery
        };
        var results = new List<ValidationResult>();
        Assert.Equal(valid, Validator.TryValidateObject(form, new ValidationContext(form), results, validateAllProperties: true));
    }

    [Fact]
    public void Summary_maps_to_the_page_with_money_text_and_prefill()
    {
        var summary = new CheckoutSummaryDto
        {
            Cart = Cart(shipping: 250, amountToFree: 3000, discount: 300),
            PaymentMethods =
            [
                new PaymentMethodOptionDto { Method = PaymentMethod.CashOnDelivery, DisplayName = "Cash on delivery" },
                new PaymentMethodOptionDto { Method = PaymentMethod.JazzCash, DisplayName = "JazzCash", IsSandbox = true, RequiresRedirect = true }
            ],
            FullName = "Ayesha Khan", Email = "ayesha@example.com"
        };

        var page = mapper.Map<CheckoutPageViewModel>(summary);

        Assert.Equal("Ayesha Khan", page.Form.FullName);
        Assert.Equal("ayesha@example.com", page.Form.Email);
        Assert.Equal(string.Empty, page.Form.Phone);
        Assert.Equal(PaymentMethod.CashOnDelivery, page.Form.PaymentMethod);

        var s = page.Summary;
        Assert.Equal("Rs 42,900", s.SubtotalText);
        Assert.True(s.HasDiscount);
        Assert.Equal("WELCOME10", s.DiscountCode);
        Assert.Equal("- Rs 300", s.DiscountText);
        Assert.Equal("Rs 250", s.DeliveryText);
        Assert.False(s.IsFreeDelivery);
        Assert.Equal("Add Rs 3,000 more for free delivery.", s.FreeDeliveryHint);
        Assert.Equal("Rs 42,850", s.GrandTotalText);
        Assert.True(s.CanCheckout);
        Assert.False(s.HasUnavailableLines);

        var line = Assert.Single(s.Lines);
        Assert.Equal("Rs 42,900", line.LineTotalText);
        Assert.Equal("Rs 21,450", line.UnitPriceText);
        Assert.Equal("/products/heritage-watch", line.Url);
        Assert.Equal(CatalogViewProfile.PlaceholderImage, line.ImageUrl);

        Assert.Equal(2, page.PaymentMethods.Count);
        Assert.Equal("Cash on delivery", page.PaymentMethods[0].Name);
        Assert.True(page.PaymentMethods[1].IsSandbox);
        Assert.Contains("JazzCash", page.PaymentMethods[1].Description);
    }

    [Fact]
    public void Free_delivery_shows_Free_and_no_hint()
    {
        var s = mapper.Map<CheckoutSummaryViewModel>(Cart(shipping: 0, amountToFree: 0));

        Assert.True(s.IsFreeDelivery);
        Assert.Equal("Free", s.DeliveryText);
        Assert.Null(s.FreeDeliveryHint);
        Assert.False(s.HasDiscount);
        Assert.Null(s.DiscountText);
    }

    [Fact]
    public void Unavailable_lines_block_checkout()
    {
        var cart = Cart();
        cart.Lines[0].IsAvailable = false;

        var s = mapper.Map<CheckoutSummaryViewModel>(cart);

        Assert.True(s.HasUnavailableLines);
        Assert.False(s.CanCheckout);
    }

    [Fact]
    public void Code_page_hides_a_throttled_repeat_on_first_view_but_shows_it_after_resend()
    {
        var order = new OrderDetailDto { OrderNumber = "BR2611281234", GrandTotal = 2250 };
        var throttled = new OtpSendResultDto { MaskedPhone = "0300 ***4567", ResendAfterSeconds = 42, Error = "Please wait 42 seconds before asking for a new code." };

        var page = mapper.Map<CodVerifyViewModel>(order);
        mapper.Map(throttled, page);
        Assert.Equal("BR2611281234", page.OrderNumber);
        Assert.Equal("Rs 2,250", page.GrandTotalText);
        Assert.Equal("0300 ***4567", page.MaskedPhone);
        Assert.Equal(42, page.ResendAfterSeconds);
        Assert.Null(page.Error);

        var resent = mapper.Map<CodVerifyViewModel>(order);
        mapper.Map(throttled, resent, o => o.Items[CheckoutViewProfile.ResendItem] = true);
        Assert.Equal(throttled.Error, resent.Error);

        var sent = mapper.Map<CodVerifyViewModel>(order);
        mapper.Map(new OtpSendResultDto { Sent = true, MaskedPhone = "0300 ***4567", ResendAfterSeconds = 60, DevelopmentCode = "123456" }, sent,
            o => o.Items[CheckoutViewProfile.ResendItem] = true);
        Assert.Equal("We sent you a new code.", sent.Notice);
        Assert.Equal("123456", sent.DevelopmentCode);
        Assert.Null(sent.Error);
    }

    [Fact]
    public void Payment_forms_and_problem_pages_map()
    {
        var start = new PaymentInitiationResultDto
        {
            Succeeded = true, Method = PaymentMethod.Easypaisa, RedirectUrl = "https://example.test/pay",
            FormFields = new() { ["amount"] = "2250.0" }, IsSandbox = true
        };

        var post = mapper.Map<AutoPostFormViewModel>(start);
        Assert.Equal(AutoPostKind.ToProvider, post.Kind);
        Assert.Equal("Easypaisa", post.ProviderName);
        Assert.Equal("https://example.test/pay", post.Url);
        Assert.Equal("2250.0", post.Fields["amount"]);

        var back = mapper.Map<AutoPostFormViewModel>(start, o => o.Items[CheckoutViewProfile.AutoPostKindItem] = AutoPostKind.BackToStore);
        Assert.Equal(AutoPostKind.BackToStore, back.Kind);

        var problem = mapper.Map<ServiceResult, PaymentProblemViewModel>(ServiceResult<PaymentInitiationResultDto>.Failure("JazzCash is not set up yet."));
        mapper.Map(new OrderDetailDto { OrderNumber = "BR1", PaymentMethod = PaymentMethod.JazzCash, PaymentStatus = PaymentStatus.Pending }, problem);
        Assert.Equal("JazzCash is not set up yet.", problem.Message);
        Assert.Equal("BR1", problem.OrderNumber);
        Assert.True(problem.CanRetry);
        Assert.True(problem.CanPayCash);

        var unmatched = mapper.Map<PaymentProblemViewModel>(new PaymentReturnResultDto { Message = "We couldn't match this payment to an order." });
        Assert.Null(unmatched.OrderNumber);
        Assert.False(unmatched.CanRetry);
    }

    [Fact]
    public void Simulator_request_maps_to_its_page()
    {
        var page = mapper.Map<PaymentSimulatorPageViewModel>(new SimulatorRequestDto
        {
            Method = PaymentMethod.JazzCash, Reference = "T123", OrderNumber = "BR1", Amount = 2250, SignatureValid = true, ReturnUrlAllowed = false,
            Fields = new() { ["pp_Amount"] = "225000" }
        });

        Assert.Equal("Rs 2,250", page.AmountText);
        Assert.Equal("JazzCash", page.MethodName);
        Assert.False(page.CanAnswer);
        Assert.Equal("/payments/simulator/jazzcash/answer", page.AnswerUrl);
        Assert.Equal("225000", page.Fields["pp_Amount"]);
    }

    [Fact]
    public void Next_step_follows_the_payment_method()
    {
        Assert.Equal("/checkout/verify/BR1", CheckoutViewProfile.NextStepUrl(new PlacedOrderDto { OrderNumber = "BR1", RequiresOtp = true }));
        Assert.Equal("/checkout/pay/BR1", CheckoutViewProfile.NextStepUrl(new PlacedOrderDto { OrderNumber = "BR1", RequiresRedirect = true }));
        Assert.Equal("/order/confirmation/BR1", CheckoutViewProfile.NextStepUrl(new PlacedOrderDto { OrderNumber = "BR1" }));
    }
}
