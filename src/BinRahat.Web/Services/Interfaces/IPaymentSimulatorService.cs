using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>
/// Development stand-in for the JazzCash and Easypaisa payment pages (on when "Payments:UseSimulator" is true).
/// It answers with data signed the same way the real provider signs it, so the store's real checks run.
/// </summary>
public interface IPaymentSimulatorService
{
    bool IsEnabled { get; }

    /// <summary>Reads and checks the request the store auto-posted.</summary>
    SimulatorRequestDto Describe(PaymentMethod method, IReadOnlyDictionary<string, string> fields);

    /// <summary>JazzCash: the signed result form to auto-post back to the store (null if the request is not acceptable).</summary>
    PaymentInitiationResultDto? BuildJazzCashResult(IReadOnlyDictionary<string, string> fields, bool approve);

    /// <summary>Easypaisa step 1 → 2: the address to send the customer back to, with an auth token.</summary>
    string? BuildEasypaisaTokenRedirect(IReadOnlyDictionary<string, string> fields, bool approve);

    /// <summary>Easypaisa step 2 → 3: the final redirect with the (simulator-signed) status.</summary>
    string? BuildEasypaisaCompleteRedirect(string authToken, string postBackUrl);
}
