using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Customer and admin sign-in and the signed-in person's own account, built on ASP.NET Identity.</summary>
public interface IAccountService
{
    Task<SignInResultDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
    /// <summary>Creates a customer, signs them in and returns the new user id.</summary>
    Task<ServiceResult<string>> RegisterCustomerAsync(RegisterDto dto, CancellationToken ct = default);
    Task LogoutAsync();

    // ---------- Forgotten password ----------
    /// <summary>Emails a reset link when an active account has this email. Says nothing about whether it does.</summary>
    Task<PasswordResetRequestResultDto> SendPasswordResetAsync(string email, CancellationToken ct = default);
    Task<ServiceResult> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken ct = default);

    // ---------- Own account ----------
    Task<ProfileDto?> GetProfileAsync(CancellationToken ct = default);
    Task<ServiceResult> UpdateProfileAsync(UpdateProfileDto dto, CancellationToken ct = default);
    /// <summary>Changes the signed-in person's password and keeps them signed in.</summary>
    Task<ServiceResult> ChangePasswordAsync(ChangePasswordDto dto, CancellationToken ct = default);
}
