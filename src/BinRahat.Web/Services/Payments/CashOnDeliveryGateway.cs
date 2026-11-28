using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Payments;

/// <summary>Cash on delivery: no online payment; the order is confirmed with an SMS code (phase 4).</summary>
public class CashOnDeliveryGateway(IOptionsMonitor<PaymentSettings> options) : IPaymentGateway
{
    private CashOnDeliverySettings Settings => options.CurrentValue.CashOnDelivery;

    public PaymentMethod Method => PaymentMethod.CashOnDelivery;
    public string DisplayName => "Cash on delivery";
    public bool IsEnabled => Settings.Enabled;
    public bool IsSandbox => false;
    public bool RequiresRedirect => false;

    public Task<PaymentInitiationResultDto> InitiateAsync(PaymentRequestDto request, CancellationToken ct = default) =>
        Task.FromResult(new PaymentInitiationResultDto
        {
            Succeeded = true,
            Method = Method,
            TransactionReference = request.TransactionReference,
            RequiresOtp = Settings.RequireOtp,
            Message = Settings.RequireOtp
                ? "We'll text you a code to confirm your cash on delivery order."
                : "Pay in cash when your order arrives."
        });

    /// <summary>COD has no gateway callback; payment is marked as received by an admin.</summary>
    public Task<PaymentCallbackResultDto> VerifyCallbackAsync(IReadOnlyDictionary<string, string> fields, CancellationToken ct = default) =>
        Task.FromResult(new PaymentCallbackResultDto { IsValidSignature = false, Status = PaymentStatus.Unpaid });
}
