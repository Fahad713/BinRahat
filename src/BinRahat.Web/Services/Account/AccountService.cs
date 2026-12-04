using System.Net;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Notification;
using BinRahat.Web.Models.Entities.Identity;
using BinRahat.Web.Models.Options;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Account;

public class AccountService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    INotificationService notifications,
    ICurrentUserService currentUser,
    IOptionsMonitor<PaymentSettings> siteOptions,
    IOptionsMonitor<EmailSettings> emailOptions,
    IHostEnvironment environment,
    IMapper mapper,
    TimeProvider clock,
    ILogger<AccountService> logger) : IAccountService
{
    private const string InvalidLogin = "That email and password don't match our records.";

    public async Task<SignInResultDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(dto.Email.Trim());
        if (user is null || !user.IsActive) return new SignInResultDto { Error = InvalidLogin };

        var result = await signInManager.PasswordSignInAsync(user, dto.Password, dto.RememberMe, lockoutOnFailure: true);
        if (result.IsLockedOut)
            return new SignInResultDto { IsLockedOut = true, Error = "Too many attempts. Please try again in 15 minutes." };
        if (!result.Succeeded) return new SignInResultDto { Error = InvalidLogin };

        user.LastLoginAt = clock.GetUtcNow().UtcDateTime;
        await userManager.UpdateAsync(user);

        return new SignInResultDto { Succeeded = true, IsAdmin = (await userManager.GetRolesAsync(user)).Any(AppRoles.IsStaffRole) };
    }

    public async Task<ServiceResult<string>> RegisterCustomerAsync(RegisterDto dto, CancellationToken ct = default)
    {
        if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
        {
            var phone = PhoneNumberHelper.NormalizePakistaniMobile(dto.PhoneNumber);
            if (phone is null) return ServiceResult<string>.Failure("Enter a Pakistani mobile number, e.g. 0300 1234567.");
            dto.PhoneNumber = phone;
        }

        if (await userManager.FindByEmailAsync(dto.Email.Trim()) is not null)
            return ServiceResult<string>.Failure("An account with this email already exists. Try signing in.");

        var user = mapper.Map<ApplicationUser>(dto);
        var created = await userManager.CreateAsync(user, dto.Password);
        if (!created.Succeeded) return ServiceResult<string>.Failure(created.Errors.Select(e => e.Description).ToArray());

        await userManager.AddToRoleAsync(user, AppRoles.Customer);
        await signInManager.SignInAsync(user, isPersistent: false);
        logger.LogInformation("New customer account {UserId}", user.Id);
        return ServiceResult<string>.Success(user.Id);
    }

    public Task LogoutAsync() => signInManager.SignOutAsync();

    // ---------- Forgotten password ----------
    public async Task<PasswordResetRequestResultDto> SendPasswordResetAsync(string email, CancellationToken ct = default)
    {
        var result = new PasswordResetRequestResultDto();
        var user = await userManager.FindByEmailAsync((email ?? string.Empty).Trim());
        if (user is null || !user.IsActive || string.IsNullOrEmpty(user.Email))
        {
            logger.LogInformation("Password reset asked for an email with no active account");
            return result;
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var link = QueryHelpers.AddQueryString(
            siteOptions.CurrentValue.SiteBaseUrl.TrimEnd('/') + "/account/reset-password",
            new Dictionary<string, string?> { ["email"] = user.Email, ["token"] = WebEncoders.Base64UrlEncode(System.Text.Encoding.UTF8.GetBytes(token)) });

        await notifications.SendEmailAsync(new EmailMessageDto
        {
            To = user.Email,
            ToName = user.FullName,
            Subject = "Reset your Bin Rahat password",
            HtmlBody = ResetEmailHtml(user.FullName, link)
        }, ct);

        // Email is in test mode while developing: show the link on the page so the flow can be tried.
        if (environment.IsDevelopment() && !emailOptions.CurrentValue.Enabled) result.DevelopmentLink = link;
        return result;
    }

    public async Task<ServiceResult> ResetPasswordAsync(ResetPasswordDto dto, CancellationToken ct = default)
    {
        const string expired = "This reset link has expired or was already used. Ask for a new one.";
        var user = await userManager.FindByEmailAsync((dto.Email ?? string.Empty).Trim());
        if (user is null || !user.IsActive) return ServiceResult.Failure(expired);

        string token;
        try { token = System.Text.Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(dto.Token ?? string.Empty)); }
        catch (FormatException) { return ServiceResult.Failure(expired); }

        var reset = await userManager.ResetPasswordAsync(user, token, dto.NewPassword);
        if (!reset.Succeeded)
        {
            return reset.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.InvalidToken))
                ? ServiceResult.Failure(expired)
                : ServiceResult.Failure(reset.Errors.Select(e => e.Description).ToArray());
        }

        // A reset also unlocks an account locked by too many wrong passwords.
        await userManager.SetLockoutEndDateAsync(user, null);
        await userManager.ResetAccessFailedCountAsync(user);
        logger.LogInformation("Password reset for user {UserId}", user.Id);
        return ServiceResult.Success();
    }

    // ---------- Own account ----------
    public async Task<ProfileDto?> GetProfileAsync(CancellationToken ct = default)
    {
        var user = await CurrentUserAsync();
        return user is null ? null : mapper.Map<ProfileDto>(user);
    }

    public async Task<ServiceResult> UpdateProfileAsync(UpdateProfileDto dto, CancellationToken ct = default)
    {
        var user = await CurrentUserAsync();
        if (user is null) return ServiceResult.Failure("Please sign in again.");

        dto.FullName = dto.FullName?.Trim() ?? string.Empty;
        if (dto.FullName.Length == 0) return ServiceResult.Failure("Enter your name.");
        if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
        {
            var phone = PhoneNumberHelper.NormalizePakistaniMobile(dto.PhoneNumber);
            if (phone is null) return ServiceResult.Failure("Enter a Pakistani mobile number, e.g. 0300 1234567.");
            dto.PhoneNumber = phone;
        }
        else
        {
            dto.PhoneNumber = null;
        }

        mapper.Map(dto, user);
        var updated = await userManager.UpdateAsync(user);
        if (!updated.Succeeded) return ServiceResult.Failure(updated.Errors.Select(e => e.Description).ToArray());

        await signInManager.RefreshSignInAsync(user); // the header greeting uses the name from the cookie
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ChangePasswordAsync(ChangePasswordDto dto, CancellationToken ct = default)
    {
        var user = await CurrentUserAsync();
        if (user is null) return ServiceResult.Failure("Please sign in again.");

        var changed = await userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!changed.Succeeded)
        {
            return changed.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch))
                ? ServiceResult.Failure("Your current password is not right.")
                : ServiceResult.Failure(changed.Errors.Select(e => e.Description).ToArray());
        }

        await signInManager.RefreshSignInAsync(user);
        logger.LogInformation("User {UserId} changed their password", user.Id);
        return ServiceResult.Success();
    }

    private async Task<ApplicationUser?> CurrentUserAsync() =>
        currentUser.UserId is string id ? await userManager.FindByIdAsync(id) : null;

    private static string ResetEmailHtml(string? name, string link)
    {
        static string H(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);
        const string serif = "'Cormorant Garamond',Georgia,'Times New Roman',serif";
        const string sans = "'Jost','Helvetica Neue',Arial,sans-serif";
        var first = (name ?? string.Empty).Trim().Split(' ', 2)[0];
        return $"""
            <div style="background:#F5F0E8;padding:32px 16px">
              <div style="max-width:520px;margin:0 auto;background:#fff;border:1px solid #E3DACB;padding:36px 32px">
                <p style="font-family:{sans};font-size:12px;letter-spacing:.18em;text-transform:uppercase;color:#7A5B30;margin:0 0 8px">Bin Rahat</p>
                <h1 style="font-family:{serif};font-weight:500;font-size:30px;color:#1C1A18;margin:0 0 16px">Reset your password</h1>
                <p style="font-family:{sans};font-size:15px;line-height:1.6;color:#292725">Hello {H(first)}, we got a request to reset the password for your account. The link works for one day.</p>
                <p style="margin:28px 0"><a href="{H(link)}" style="background:#1C1A18;color:#FFF8EE;font-family:{sans};font-size:13px;letter-spacing:.14em;text-transform:uppercase;text-decoration:none;padding:14px 26px;display:inline-block">Choose a new password</a></p>
                <p style="font-family:{sans};font-size:13px;line-height:1.6;color:#6B635A">If you didn't ask for this, ignore this email: your password stays the same.</p>
              </div>
            </div>
            """;
    }
}
