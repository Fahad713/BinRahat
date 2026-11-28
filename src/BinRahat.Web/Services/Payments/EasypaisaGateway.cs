using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Payments;

/// <summary>
/// Easypaisa hosted checkout (Easypay), three browser steps:
/// 1. the browser auto-posts the signed request to Index.jsf;
/// 2. Easypay sends the customer back to <c>ReturnPath</c> with an <c>auth_token</c>, which is
///    auto-posted to Confirm.jsf (<see cref="ContinueAsync"/>);
/// 3. Easypay sends the customer to <c>CompletePath</c> with the status.
/// The status in step 3 is not signed, so an order is only marked paid after the transaction
/// inquiry API confirms it (or, in development, after the sandbox simulator's signature checks out).
/// </summary>
public class EasypaisaGateway(
    IOptionsMonitor<PaymentSettings> options,
    IHttpClientFactory httpClientFactory,
    ILogger<EasypaisaGateway> logger) : IPaymentGateway
{
    /// <summary>Field the sandbox simulator adds to its final redirect (HMAC of reference|status|amount with the hash key).</summary>
    public const string SimulatorSignatureField = "sim_signature";

    private PaymentSettings Root => options.CurrentValue;
    private EasypaisaSettings Settings => Root.Easypaisa;
    private string BaseUrl => Root.SiteBaseUrl.TrimEnd('/');

    public PaymentMethod Method => PaymentMethod.Easypaisa;
    public string DisplayName => "Easypaisa";
    public bool IsEnabled => Settings.Enabled;
    public bool IsSandbox => Settings.Sandbox || Root.UseSimulator;
    public bool RequiresRedirect => true;

    private bool IsConfigured => !string.IsNullOrWhiteSpace(Settings.StoreId) && !string.IsNullOrWhiteSpace(Settings.HashKey);

    private bool CanInquire =>
        !string.IsNullOrWhiteSpace(Settings.AccountNumber) &&
        !string.IsNullOrWhiteSpace(Settings.ApiUsername) &&
        !string.IsNullOrWhiteSpace(Settings.ApiPassword);

    public Task<PaymentInitiationResultDto> InitiateAsync(PaymentRequestDto request, CancellationToken ct = default)
    {
        if (!IsConfigured)
            return Task.FromResult(PaymentInitiationResultDto.Fail(Method, "Easypaisa is not set up yet (store ID and hash key are missing)."));

        var expiry = DateTime.UtcNow.AddHours(5 + Settings.ExpiryHours); // Pakistan time
        var fields = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["amount"] = request.Amount.ToString("0.0", CultureInfo.InvariantCulture),
            ["autoRedirect"] = "1",
            ["emailAddr"] = request.CustomerEmail ?? string.Empty,
            ["expiryDate"] = expiry.ToString("yyyyMMdd HHmmss", CultureInfo.InvariantCulture),
            ["mobileNum"] = ToLocalMobile(request.CustomerPhone),
            ["orderRefNum"] = request.TransactionReference,
            ["paymentMethod"] = "MA_PAYMENT_METHOD",
            ["postBackURL"] = BaseUrl + Settings.ReturnPath,
            ["storeId"] = Settings.StoreId!
        };
        fields["merchantHashedReq"] = ComputeHashedRequest(fields, Settings.HashKey!);

        return Task.FromResult(new PaymentInitiationResultDto
        {
            Succeeded = true,
            Method = Method,
            TransactionReference = request.TransactionReference,
            RedirectUrl = Root.UseSimulator ? BaseUrl + "/payments/simulator/easypaisa" : Settings.Sandbox ? Settings.SandboxUrl : Settings.LiveUrl,
            FormFields = new Dictionary<string, string>(fields),
            IsSandbox = IsSandbox
        });
    }

    /// <summary>Step 2: an auth token came back, so post it to the confirm page.</summary>
    public Task<PaymentInitiationResultDto?> ContinueAsync(IReadOnlyDictionary<string, string> fields, CancellationToken ct = default)
    {
        if (!fields.TryGetValue("auth_token", out var token) || string.IsNullOrWhiteSpace(token))
            return Task.FromResult<PaymentInitiationResultDto?>(null);

        return Task.FromResult<PaymentInitiationResultDto?>(new PaymentInitiationResultDto
        {
            Succeeded = true,
            Method = Method,
            RedirectUrl = Root.UseSimulator ? BaseUrl + "/payments/simulator/easypaisa/confirm" : Settings.Sandbox ? Settings.SandboxConfirmUrl : Settings.LiveConfirmUrl,
            FormFields = new Dictionary<string, string>
            {
                ["auth_token"] = token,
                ["postBackURL"] = BaseUrl + Settings.CompletePath
            },
            IsSandbox = IsSandbox
        });
    }

    /// <summary>Step 3: read the status, then confirm it before anything is marked paid.</summary>
    public async Task<PaymentCallbackResultDto> VerifyCallbackAsync(IReadOnlyDictionary<string, string> fields, CancellationToken ct = default)
    {
        fields.TryGetValue("orderRefNumber", out var reference);
        fields.TryGetValue("status", out var status);
        fields.TryGetValue("desc", out var description);

        var result = new PaymentCallbackResultDto
        {
            TransactionReference = reference ?? string.Empty,
            ResponseCode = status,
            ResponseMessage = description
        };

        if (Root.UseSimulator)
        {
            fields.TryGetValue("amount", out var amount);
            fields.TryGetValue(SimulatorSignatureField, out var signature);
            var expected = IsConfigured ? ComputeSimulatorSignature(reference ?? "", status ?? "", amount ?? "", Settings.HashKey!) : null;
            result.IsValidSignature = expected is not null && signature is not null &&
                                      CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(signature));
            result.Status = !result.IsValidSignature ? PaymentStatus.Failed : status == "0000" ? PaymentStatus.Paid : PaymentStatus.Failed;
            return result;
        }

        if (!CanInquire || string.IsNullOrEmpty(reference))
        {
            // Without the inquiry API the redirect alone cannot be trusted.
            result.IsValidSignature = false;
            result.Status = PaymentStatus.Pending;
            result.ResponseMessage = "Waiting for Easypaisa to confirm the payment.";
            return result;
        }

        var inquiry = await InquireAsync(reference, ct);
        result.IsValidSignature = inquiry is not null;
        result.ProviderTransactionId = inquiry?.TransactionId;
        result.Status = inquiry?.TransactionStatus?.ToUpperInvariant() switch
        {
            "PAID" => PaymentStatus.Paid,
            "PENDING" or "INITIATED" => PaymentStatus.Pending,
            null => PaymentStatus.Pending,
            _ => PaymentStatus.Failed
        };
        return result;
    }

    private async Task<InquiryResponse?> InquireAsync(string reference, CancellationToken ct)
    {
        try
        {
            var client = httpClientFactory.CreateClient(nameof(EasypaisaGateway));
            using var request = new HttpRequestMessage(HttpMethod.Post, Settings.Sandbox ? Settings.SandboxInquiryUrl : Settings.LiveInquiryUrl)
            {
                Content = JsonContent.Create(new { orderId = reference, storeId = Settings.StoreId, accountNum = Settings.AccountNumber })
            };
            request.Headers.Add("Credentials", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Settings.ApiUsername}:{Settings.ApiPassword}")));
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = await client.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode) return null;
            var body = await response.Content.ReadFromJsonAsync<InquiryResponse>(ct);
            return body?.ResponseCode == "0000" ? body : null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Easypaisa inquiry failed for {Reference}", reference);
            return null;
        }
    }

    private sealed class InquiryResponse
    {
        [JsonPropertyName("responseCode")] public string? ResponseCode { get; set; }
        [JsonPropertyName("transactionStatus")] public string? TransactionStatus { get; set; }
        [JsonPropertyName("transactionId")] public string? TransactionId { get; set; }
    }

    /// <summary>AES (ECB, PKCS7) of "key=value&amp;..." sorted by key, Base64 encoded.</summary>
    public static string ComputeHashedRequest(IEnumerable<KeyValuePair<string, string>> fields, string hashKey)
    {
        var plain = string.Join("&", fields
            .Where(f => f.Key != "merchantHashedReq" && !string.IsNullOrEmpty(f.Value))
            .OrderBy(f => f.Key, StringComparer.Ordinal)
            .Select(f => $"{f.Key}={f.Value}"));
        using var aes = Aes.Create();
        aes.Key = Encoding.UTF8.GetBytes(hashKey);
        var encrypted = aes.EncryptEcb(Encoding.UTF8.GetBytes(plain), PaddingMode.PKCS7);
        return Convert.ToBase64String(encrypted);
    }

    /// <summary>Signature the development simulator puts on its final redirect.</summary>
    public static string ComputeSimulatorSignature(string reference, string status, string amount, string hashKey) =>
        Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(hashKey), Encoding.UTF8.GetBytes($"{reference}|{status}|{amount}")));

    private static string ToLocalMobile(string phone)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        return digits.StartsWith("92") ? "0" + digits[2..] : digits;
    }
}
