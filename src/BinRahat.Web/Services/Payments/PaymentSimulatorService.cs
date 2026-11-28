using System.Globalization;
using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Payments;

/// <inheritdoc cref="IPaymentSimulatorService"/>
public class PaymentSimulatorService(
    IOptionsMonitor<PaymentSettings> options,
    IDataProtectionProvider dataProtection) : IPaymentSimulatorService
{
    private PaymentSettings Root => options.CurrentValue;
    private string BaseUrl => Root.SiteBaseUrl.TrimEnd('/');
    private IDataProtector TokenProtector => dataProtection.CreateProtector("BinRahat.PaymentSimulator.Easypaisa");

    public bool IsEnabled => Root.UseSimulator;

    public SimulatorRequestDto Describe(PaymentMethod method, IReadOnlyDictionary<string, string> fields)
    {
        string Get(string key) => fields.TryGetValue(key, out var v) ? v : string.Empty;
        var dto = new SimulatorRequestDto { Method = method, Fields = new Dictionary<string, string>(fields) };

        if (method == PaymentMethod.JazzCash)
        {
            dto.Reference = Get("pp_TxnRefNo");
            dto.OrderNumber = Get("pp_BillReference");
            dto.Amount = long.TryParse(Get("pp_Amount"), out var paisa) ? paisa / 100m : 0;
            dto.ReturnUrlAllowed = IsOwnUrl(Get("pp_ReturnURL"));
            var salt = Root.JazzCash.IntegritySalt;
            dto.SignatureValid = !string.IsNullOrEmpty(salt) &&
                                 string.Equals(JazzCashGateway.ComputeSecureHash(fields, salt), Get("pp_SecureHash"), StringComparison.OrdinalIgnoreCase);
        }
        else if (method == PaymentMethod.Easypaisa)
        {
            dto.Reference = Get("orderRefNum");
            dto.Amount = decimal.TryParse(Get("amount"), NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) ? amount : 0;
            dto.ReturnUrlAllowed = IsOwnUrl(Get("postBackURL"));
            var key = Root.Easypaisa.HashKey;
            dto.SignatureValid = !string.IsNullOrEmpty(key) && EasypaisaGateway.ComputeHashedRequest(fields, key) == Get("merchantHashedReq");
        }

        return dto;
    }

    public PaymentInitiationResultDto? BuildJazzCashResult(IReadOnlyDictionary<string, string> fields, bool approve)
    {
        var request = Describe(PaymentMethod.JazzCash, fields);
        var salt = Root.JazzCash.IntegritySalt;
        if (!IsEnabled || !request.SignatureValid || !request.ReturnUrlAllowed || string.IsNullOrEmpty(salt)) return null;

        string Get(string key) => fields.TryGetValue(key, out var v) ? v : string.Empty;
        var result = new Dictionary<string, string>
        {
            ["pp_Version"] = Get("pp_Version"),
            ["pp_TxnType"] = "MWALLET",
            ["pp_Language"] = Get("pp_Language"),
            ["pp_MerchantID"] = Get("pp_MerchantID"),
            ["pp_SubMerchantID"] = string.Empty,
            ["pp_BankID"] = string.Empty,
            ["pp_ProductID"] = string.Empty,
            ["pp_TxnRefNo"] = request.Reference,
            ["pp_Amount"] = Get("pp_Amount"),
            ["pp_TxnCurrency"] = "PKR",
            ["pp_TxnDateTime"] = Get("pp_TxnDateTime"),
            ["pp_BillReference"] = Get("pp_BillReference"),
            ["pp_Description"] = Get("pp_Description"),
            ["pp_ResponseCode"] = approve ? "000" : "199",
            ["pp_ResponseMessage"] = approve ? "Thank you for using JazzCash, your transaction was successful. (sandbox simulator)" : "Transaction declined. (sandbox simulator)",
            ["pp_RetreivalReferenceNo"] = approve ? "SIM" + DateTime.UtcNow.ToString("yyMMddHHmmss", CultureInfo.InvariantCulture) : string.Empty,
            ["pp_AuthCode"] = approve ? "SIM001" : string.Empty,
            ["ppmpf_1"] = Get("ppmpf_1"),
            ["ppmpf_2"] = string.Empty,
            ["ppmpf_3"] = string.Empty,
            ["ppmpf_4"] = string.Empty,
            ["ppmpf_5"] = string.Empty
        };
        result["pp_SecureHash"] = JazzCashGateway.ComputeSecureHash(result, salt);

        return new PaymentInitiationResultDto
        {
            Succeeded = true,
            Method = PaymentMethod.JazzCash,
            TransactionReference = request.Reference,
            RedirectUrl = Get("pp_ReturnURL"),
            FormFields = result,
            IsSandbox = true
        };
    }

    public string? BuildEasypaisaTokenRedirect(IReadOnlyDictionary<string, string> fields, bool approve)
    {
        var request = Describe(PaymentMethod.Easypaisa, fields);
        if (!IsEnabled || !request.SignatureValid || !request.ReturnUrlAllowed) return null;

        var token = TokenProtector.Protect(string.Join('|', request.Reference, fields["amount"], approve ? "1" : "0"));
        return QueryHelpers.AddQueryString(fields["postBackURL"], new Dictionary<string, string?>
        {
            ["auth_token"] = token,
            ["postBackURL"] = fields["postBackURL"]
        });
    }

    public string? BuildEasypaisaCompleteRedirect(string authToken, string postBackUrl)
    {
        var key = Root.Easypaisa.HashKey;
        if (!IsEnabled || !IsOwnUrl(postBackUrl) || string.IsNullOrEmpty(key)) return null;

        string[] parts;
        try { parts = TokenProtector.Unprotect(authToken).Split('|'); }
        catch (System.Security.Cryptography.CryptographicException) { return null; }
        if (parts.Length != 3) return null;

        var (reference, amount, approved) = (parts[0], parts[1], parts[2] == "1");
        var status = approved ? "0000" : "0001";
        return QueryHelpers.AddQueryString(postBackUrl, new Dictionary<string, string?>
        {
            ["status"] = status,
            ["desc"] = approved ? "Payment received (sandbox simulator)" : "Payment declined (sandbox simulator)",
            ["orderRefNumber"] = reference,
            ["amount"] = amount,
            [EasypaisaGateway.SimulatorSignatureField] = EasypaisaGateway.ComputeSimulatorSignature(reference, status, amount, key)
        });
    }

    /// <summary>The simulator only ever sends the customer back to this site.</summary>
    private bool IsOwnUrl(string url) =>
        !string.IsNullOrEmpty(url) && url.StartsWith(BaseUrl + "/", StringComparison.OrdinalIgnoreCase);
}
