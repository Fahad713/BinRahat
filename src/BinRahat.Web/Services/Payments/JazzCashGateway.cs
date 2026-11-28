using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Payments;

/// <summary>
/// JazzCash hosted checkout ("Page Redirection", API v1.1). The browser auto-posts the
/// returned fields to JazzCash; JazzCash posts the result back to the return URL.
/// SHELL: field building and hashing are in place; it will be tested end to end against
/// the JazzCash sandbox in phase 4, once sandbox merchant credentials are configured.
/// </summary>
public class JazzCashGateway(IOptionsMonitor<PaymentSettings> options) : IPaymentGateway
{
    private PaymentSettings Root => options.CurrentValue;
    private JazzCashSettings Settings => Root.JazzCash;

    public PaymentMethod Method => PaymentMethod.JazzCash;
    public string DisplayName => "JazzCash";
    public bool IsEnabled => Settings.Enabled;
    public bool IsSandbox => Settings.Sandbox;
    public bool RequiresRedirect => true;

    private bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Settings.MerchantId) &&
        !string.IsNullOrWhiteSpace(Settings.Password) &&
        !string.IsNullOrWhiteSpace(Settings.IntegritySalt);

    public Task<PaymentInitiationResultDto> InitiateAsync(PaymentRequestDto request, CancellationToken ct = default)
    {
        if (!IsConfigured)
            return Task.FromResult(PaymentInitiationResultDto.Fail(Method, "JazzCash is not set up yet (merchant ID, password and integrity salt are missing)."));

        // JazzCash expects Pakistan time (UTC+5, no daylight saving).
        var now = DateTime.UtcNow.AddHours(5);
        var fields = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["pp_Version"] = "1.1",
            ["pp_TxnType"] = string.Empty,
            ["pp_Language"] = "EN",
            ["pp_MerchantID"] = Settings.MerchantId!,
            ["pp_SubMerchantID"] = string.Empty,
            ["pp_Password"] = Settings.Password!,
            ["pp_BankID"] = string.Empty,
            ["pp_ProductID"] = string.Empty,
            ["pp_TxnRefNo"] = request.TransactionReference,
            // Amount in paisa, no decimals.
            ["pp_Amount"] = ((long)Math.Round(request.Amount * 100m, MidpointRounding.AwayFromZero)).ToString(CultureInfo.InvariantCulture),
            ["pp_TxnCurrency"] = "PKR",
            ["pp_TxnDateTime"] = now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture),
            ["pp_BillReference"] = request.OrderNumber,
            ["pp_Description"] = Truncate(request.Description ?? $"Bin Rahat order {request.OrderNumber}", 100),
            ["pp_TxnExpiryDateTime"] = now.AddHours(Settings.ExpiryHours).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture),
            ["pp_ReturnURL"] = Root.SiteBaseUrl.TrimEnd('/') + Settings.ReturnPath,
            ["ppmpf_1"] = request.CustomerPhone,
            ["ppmpf_2"] = string.Empty,
            ["ppmpf_3"] = string.Empty,
            ["ppmpf_4"] = string.Empty,
            ["ppmpf_5"] = string.Empty
        };
        fields["pp_SecureHash"] = ComputeSecureHash(fields, Settings.IntegritySalt!);

        return Task.FromResult(new PaymentInitiationResultDto
        {
            Succeeded = true,
            Method = Method,
            TransactionReference = request.TransactionReference,
            RedirectUrl = Root.UseSimulator ? Root.SiteBaseUrl.TrimEnd('/') + "/payments/simulator/jazzcash" : Settings.Sandbox ? Settings.SandboxUrl : Settings.LiveUrl,
            FormFields = new Dictionary<string, string>(fields),
            IsSandbox = Settings.Sandbox
        });
    }

    public Task<PaymentCallbackResultDto> VerifyCallbackAsync(IReadOnlyDictionary<string, string> fields, CancellationToken ct = default)
    {
        fields.TryGetValue("pp_SecureHash", out var receivedHash);
        fields.TryGetValue("pp_ResponseCode", out var code);
        fields.TryGetValue("pp_ResponseMessage", out var message);
        fields.TryGetValue("pp_TxnRefNo", out var reference);
        fields.TryGetValue("pp_RetreivalReferenceNo", out var providerId);

        var expected = IsConfigured
            ? ComputeSecureHash(new SortedDictionary<string, string>(
                fields.Where(f => f.Key != "pp_SecureHash").ToDictionary(f => f.Key, f => f.Value), StringComparer.Ordinal),
                Settings.IntegritySalt!)
            : null;
        var validSignature = expected is not null && receivedHash is not null &&
                             CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(receivedHash.ToUpperInvariant()));

        // 000 = paid, 124/157 = waiting for the customer (voucher / wallet confirmation).
        var status = !validSignature ? PaymentStatus.Failed
            : code switch { "000" => PaymentStatus.Paid, "124" or "157" => PaymentStatus.Pending, _ => PaymentStatus.Failed };

        return Task.FromResult(new PaymentCallbackResultDto
        {
            IsValidSignature = validSignature,
            Status = status,
            TransactionReference = reference ?? string.Empty,
            ProviderTransactionId = providerId,
            ResponseCode = code,
            ResponseMessage = message
        });
    }

    /// <summary>HMAC-SHA256 over "salt&amp;value1&amp;value2..." (non-empty pp* values sorted by field name), upper-case hex.</summary>
    public static string ComputeSecureHash(IEnumerable<KeyValuePair<string, string>> fields, string integritySalt)
    {
        var values = fields.OrderBy(f => f.Key, StringComparer.Ordinal)
            .Where(f => f.Key.StartsWith("pp", StringComparison.Ordinal) && f.Key != "pp_SecureHash" && !string.IsNullOrEmpty(f.Value))
            .Select(f => f.Value);
        var message = integritySalt + "&" + string.Join("&", values);

        var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(integritySalt), Encoding.UTF8.GetBytes(message));
        return Convert.ToHexString(hash);
    }

    private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];
}
