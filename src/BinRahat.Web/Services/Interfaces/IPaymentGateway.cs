using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>
/// One payment provider (JazzCash, Easypaisa, cash on delivery...). To add Meezan Bank or UBL
/// later: add a <see cref="PaymentMethod"/> value, implement this interface and register it.
/// </summary>
public interface IPaymentGateway
{
    PaymentMethod Method { get; }
    string DisplayName { get; }
    bool IsEnabled { get; }
    bool IsSandbox { get; }

    /// <summary>True when the customer is sent to the provider's own payment page.</summary>
    bool RequiresRedirect { get; }

    Task<PaymentInitiationResultDto> InitiateAsync(PaymentRequestDto request, CancellationToken ct = default);

    /// <summary>
    /// For providers with more than one browser step (Easypaisa sends back an auth token that must be
    /// posted to its confirm page): returns the next auto-posted form, or null when <paramref name="fields"/>
    /// already hold the final result.
    /// </summary>
    Task<PaymentInitiationResultDto?> ContinueAsync(IReadOnlyDictionary<string, string> fields, CancellationToken ct = default) =>
        Task.FromResult<PaymentInitiationResultDto?>(null);

    /// <summary>Checks the signature and result of the data the provider posts back.</summary>
    Task<PaymentCallbackResultDto> VerifyCallbackAsync(IReadOnlyDictionary<string, string> fields, CancellationToken ct = default);
}
