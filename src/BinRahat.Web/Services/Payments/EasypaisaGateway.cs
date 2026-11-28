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
/// Easypaisa hosted checkout (Easypay). The browser auto-posts the fields to Easypay; the
/// request is signed with AES using the store's hash key.
/// SHELL: request building is in place. The return/confirm step and status inquiry are
/// completed and tested against the Easypay sandbox in phase 4, once a store ID and hash key exist.
/// </summary>
public class EasypaisaGateway(IOptionsMonitor<PaymentSettings> options) : IPaymentGateway
{
    private PaymentSettings Root => options.CurrentValue;
    private EasypaisaSettings Settings => Root.Easypaisa;

    public PaymentMethod Method => PaymentMethod.Easypaisa;
    public string DisplayName => "Easypaisa";
    public bool IsEnabled => Settings.Enabled;
    public bool IsSandbox => Settings.Sandbox;
    public bool RequiresRedirect => true;

    private bool IsConfigured => !string.IsNullOrWhiteSpace(Settings.StoreId) && !string.IsNullOrWhiteSpace(Settings.HashKey);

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
            ["postBackURL"] = Root.SiteBaseUrl.TrimEnd('/') + Settings.ReturnPath,
            ["storeId"] = Settings.StoreId!
        };
        fields["merchantHashedReq"] = ComputeHashedRequest(fields, Settings.HashKey!);

        return Task.FromResult(new PaymentInitiationResultDto
        {
            Succeeded = true,
            Method = Method,
            TransactionReference = request.TransactionReference,
            RedirectUrl = Settings.Sandbox ? Settings.SandboxUrl : Settings.LiveUrl,
            FormFields = new Dictionary<string, string>(fields),
            IsSandbox = Settings.Sandbox
        });
    }

    public Task<PaymentCallbackResultDto> VerifyCallbackAsync(IReadOnlyDictionary<string, string> fields, CancellationToken ct = default)
    {
        // TODO (phase 4): confirm with Easypay (auth_token → Confirm.jsf) and check the final status
        // through the transaction inquiry API before marking anything as paid.
        fields.TryGetValue("orderRefNumber", out var reference);
        fields.TryGetValue("status", out var status);
        return Task.FromResult(new PaymentCallbackResultDto
        {
            IsValidSignature = false,
            Status = PaymentStatus.Pending,
            TransactionReference = reference ?? string.Empty,
            ResponseCode = status,
            ResponseMessage = "Easypaisa confirmation is completed in phase 4."
        });
    }

    /// <summary>AES (ECB, PKCS7) of "key=value&amp;..." sorted by key, Base64 encoded.</summary>
    private static string ComputeHashedRequest(SortedDictionary<string, string> fields, string hashKey)
    {
        var plain = string.Join("&", fields.Where(f => !string.IsNullOrEmpty(f.Value)).Select(f => $"{f.Key}={f.Value}"));
        using var aes = Aes.Create();
        aes.Key = Encoding.UTF8.GetBytes(hashKey);
        var encrypted = aes.EncryptEcb(Encoding.UTF8.GetBytes(plain), PaddingMode.PKCS7);
        return Convert.ToBase64String(encrypted);
    }

    private static string ToLocalMobile(string phone)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        return digits.StartsWith("92") ? "0" + digits[2..] : digits;
    }
}
