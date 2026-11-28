using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>One-time text-message codes (cash on delivery confirmation, phone checks). Only a hash is stored.</summary>
public interface IOtpService
{
    /// <param name="reference">What the code is for, e.g. the order number.</param>
    Task<OtpSendResultDto> SendAsync(string phone, OtpPurpose purpose, string? reference, CancellationToken ct = default);

    Task<ServiceResult> VerifyAsync(string phone, OtpPurpose purpose, string? reference, string code, CancellationToken ct = default);
}
