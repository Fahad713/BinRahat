using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Repositories;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using BinRahat.Web.Services.Payments;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace BinRahat.Tests;

public class HelperAndPaymentTests
{
    [Theory]
    [InlineData("0300 1234567", "923001234567")]
    [InlineData("+92 300 1234567", "923001234567")]
    [InlineData("923001234567", "923001234567")]
    [InlineData("3001234567", "923001234567")]
    [InlineData("0092-300-1234567", "923001234567")]
    [InlineData("042 1234567", null)]
    [InlineData("12345", null)]
    public void Pakistani_mobile_numbers_are_normalised(string input, string? expected) =>
        Assert.Equal(expected, PhoneNumberHelper.NormalizePakistaniMobile(input));

    private sealed class StaticOptions<T>(T value) : IOptionsMonitor<T>
    {
        public T CurrentValue => value;
        public T Get(string? name) => value;
        public IDisposable? OnChange(Action<T, string?> listener) => null;
    }

    private static PaymentService CreatePaymentService(PaymentSettings settings)
    {
        var options = new StaticOptions<PaymentSettings>(settings);
        IPaymentGateway[] gateways = [new CashOnDeliveryGateway(options), new JazzCashGateway(options), new EasypaisaGateway(options, new NoHttpClientFactory(), NullLogger<EasypaisaGateway>.Instance)];
        var context = TestHelpers.CreateContext();
        return new PaymentService(gateways, new PaymentTransactionRepository(context), TestHelpers.CreateMapper(),
            TimeProvider.System, NullLogger<PaymentService>.Instance);
    }

    [Fact]
    public void Only_enabled_payment_methods_are_offered()
    {
        var settings = new PaymentSettings();
        settings.Easypaisa.Enabled = false;

        var methods = CreatePaymentService(settings).GetAvailableMethods().Select(m => m.Method).ToList();

        Assert.Equal([PaymentMethod.CashOnDelivery, PaymentMethod.JazzCash], methods);
    }

    [Fact]
    public async Task Cash_on_delivery_needs_an_sms_code_and_no_redirect()
    {
        var result = await CreatePaymentService(new PaymentSettings()).InitiateAsync(new PaymentRequestDto
        {
            Method = PaymentMethod.CashOnDelivery, Amount = 4500, OrderNumber = "BR-1001", CustomerPhone = "03001234567"
        });

        Assert.True(result.Succeeded);
        Assert.True(result.RequiresOtp);
        Assert.Null(result.RedirectUrl);
        Assert.StartsWith("BR", result.TransactionReference);
        Assert.Equal(20, result.TransactionReference.Length);
    }

    [Fact]
    public async Task JazzCash_without_credentials_fails_politely()
    {
        var result = await CreatePaymentService(new PaymentSettings()).InitiateAsync(new PaymentRequestDto
        {
            Method = PaymentMethod.JazzCash, Amount = 4500, OrderNumber = "BR-1001", CustomerPhone = "03001234567"
        });

        Assert.False(result.Succeeded);
        Assert.Contains("not set up", result.Message);
    }

    [Fact]
    public async Task JazzCash_signs_its_request_and_accepts_its_own_signature()
    {
        var settings = new PaymentSettings();
        settings.JazzCash.MerchantId = "MC00000";
        settings.JazzCash.Password = "test-password";
        settings.JazzCash.IntegritySalt = "test-salt";
        var gateway = new JazzCashGateway(new StaticOptions<PaymentSettings>(settings));

        var init = await gateway.InitiateAsync(new PaymentRequestDto
        {
            Method = PaymentMethod.JazzCash, Amount = 1234.50m, OrderNumber = "BR-1001",
            CustomerPhone = "03001234567", TransactionReference = "BR20261128000000ABCD"
        });

        Assert.True(init.Succeeded);
        Assert.Equal("123450", init.FormFields["pp_Amount"]);
        Assert.Contains("sandbox", init.RedirectUrl);

        // Simulate JazzCash posting back a successful result signed with the same salt.
        var callback = new Dictionary<string, string>(init.FormFields) { ["pp_ResponseCode"] = "000" };
        callback.Remove("pp_SecureHash");
        var signedCallback = WithHash(callback, settings.JazzCash.IntegritySalt);

        var verify = await gateway.VerifyCallbackAsync(signedCallback);
        Assert.True(verify.IsValidSignature);
        Assert.Equal(PaymentStatus.Paid, verify.Status);

        // Someone changes the amount after JazzCash signed it.
        var tampered = new Dictionary<string, string>(signedCallback) { ["pp_Amount"] = "100" };
        var tamperedResult = await gateway.VerifyCallbackAsync(tampered);
        Assert.False(tamperedResult.IsValidSignature);
        Assert.Equal(PaymentStatus.Failed, tamperedResult.Status);
    }

    /// <summary>Signs fields the way JazzCash documents it (independent of the gateway's own code).</summary>
    private static Dictionary<string, string> WithHash(Dictionary<string, string> fields, string salt)
    {
        var sorted = new SortedDictionary<string, string>(fields, StringComparer.Ordinal);
        var message = salt + "&" + string.Join("&", sorted.Where(f => f.Key.StartsWith("pp") && !string.IsNullOrEmpty(f.Value)).Select(f => f.Value));
        var hash = Convert.ToHexString(System.Security.Cryptography.HMACSHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(salt), System.Text.Encoding.UTF8.GetBytes(message)));
        return new Dictionary<string, string>(fields) { ["pp_SecureHash"] = hash };
    }
}
