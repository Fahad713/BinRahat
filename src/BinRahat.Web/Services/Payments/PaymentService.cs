using System.Security.Cryptography;
using System.Text.Json;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Repositories.Interfaces;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Payments;

/// <summary>
/// Chooses the gateway for a payment method, gives every attempt a unique reference and
/// records it in PaymentTransactions (secrets such as passwords and hashes are never stored).
/// </summary>
public class PaymentService(
    IEnumerable<IPaymentGateway> gateways,
    IPaymentTransactionRepository transactions,
    IMapper mapper,
    TimeProvider clock,
    ILogger<PaymentService> logger) : IPaymentService
{
    private static readonly HashSet<string> SecretFields = ["pp_Password", "pp_SecureHash", "merchantHashedReq"];

    public IReadOnlyList<PaymentMethodOptionDto> GetAvailableMethods() =>
        mapper.Map<List<PaymentMethodOptionDto>>(gateways.Where(g => g.IsEnabled).OrderBy(g => g.Method));

    public async Task<PaymentInitiationResultDto> InitiateAsync(PaymentRequestDto request, CancellationToken ct = default)
    {
        var gateway = FindGateway(request.Method);
        if (gateway is null || !gateway.IsEnabled)
            return PaymentInitiationResultDto.Fail(request.Method, "This payment method is not available.");
        if (request.Amount <= 0)
            return PaymentInitiationResultDto.Fail(request.Method, "The amount must be more than zero.");

        request.TransactionReference = NewReference();
        var result = await gateway.InitiateAsync(request, ct);

        if (result.Succeeded && request.OrderId > 0)
        {
            var transaction = mapper.Map<PaymentTransaction>(request);
            transaction.IsSandbox = result.IsSandbox;
            transaction.RequestPayload = JsonSerializer.Serialize(
                result.FormFields.Where(f => !SecretFields.Contains(f.Key)).ToDictionary(f => f.Key, f => f.Value));
            await transactions.PostAsync(transaction, ct);
        }

        return result;
    }

    public Task<PaymentInitiationResultDto?> ContinueAsync(
        PaymentMethod method, IReadOnlyDictionary<string, string> fields, CancellationToken ct = default)
    {
        var gateway = FindGateway(method);
        return gateway is null ? Task.FromResult<PaymentInitiationResultDto?>(null) : gateway.ContinueAsync(fields, ct);
    }

    public async Task<PaymentCallbackResultDto> HandleCallbackAsync(
        PaymentMethod method, IReadOnlyDictionary<string, string> fields, CancellationToken ct = default)
    {
        var gateway = FindGateway(method) ?? throw new InvalidOperationException($"No gateway for {method}.");
        var result = await gateway.VerifyCallbackAsync(fields, ct);

        if (!result.IsValidSignature)
            logger.LogWarning("{Method} callback with an invalid or unchecked signature for {Reference}", method, result.TransactionReference);

        var transaction = string.IsNullOrEmpty(result.TransactionReference)
            ? null
            : await transactions.GetFirstAsync(t => t.TransactionReference == result.TransactionReference && t.Method == method, ct: ct);
        if (transaction is null)
        {
            logger.LogWarning("{Method} callback for unknown reference {Reference}", method, result.TransactionReference);
            result.Status = PaymentStatus.Failed;
            return result;
        }

        result.OrderId = transaction.OrderId;

        // A paid attempt is final: a repeated or replayed callback never changes it.
        if (transaction.Status == PaymentStatus.Paid)
        {
            result.Status = PaymentStatus.Paid;
            return result;
        }

        // Unsigned or forged data is never written over the attempt.
        if (!result.IsValidSignature) return result;

        {
            await transactions.PatchAsync(transaction.Id, t =>
            {
                mapper.Map(result, t);
                t.ResponsePayload = JsonSerializer.Serialize(fields.Where(f => !SecretFields.Contains(f.Key)).ToDictionary(f => f.Key, f => f.Value));
                if (result.Status is PaymentStatus.Paid or PaymentStatus.Failed) t.CompletedAt = clock.GetUtcNow().UtcDateTime;
            }, ct);
        }

        return result;
    }

    private IPaymentGateway? FindGateway(PaymentMethod method) => gateways.FirstOrDefault(g => g.Method == method);

    /// <summary>e.g. BR20261128143005A1B2 (unique per attempt, max 20 characters for JazzCash).</summary>
    private string NewReference() =>
        $"BR{clock.GetUtcNow().AddHours(5):yyyyMMddHHmmss}{Convert.ToHexString(RandomNumberGenerator.GetBytes(2))}";
}
