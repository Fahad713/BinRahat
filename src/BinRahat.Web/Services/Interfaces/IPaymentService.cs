using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>The checkout talks only to this service; it picks the right gateway and records every attempt.</summary>
public interface IPaymentService
{
    IReadOnlyList<PaymentMethodOptionDto> GetAvailableMethods();
    Task<PaymentInitiationResultDto> InitiateAsync(PaymentRequestDto request, CancellationToken ct = default);

    /// <summary>The provider's next browser step, or null when the fields hold the final result.</summary>
    Task<PaymentInitiationResultDto?> ContinueAsync(PaymentMethod method, IReadOnlyDictionary<string, string> fields, CancellationToken ct = default);

    Task<PaymentCallbackResultDto> HandleCallbackAsync(PaymentMethod method, IReadOnlyDictionary<string, string> fields, CancellationToken ct = default);
}
