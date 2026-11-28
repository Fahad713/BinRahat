using AutoMapper;
using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.Entities.Identity;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BinRahat.Web.Services.Account;

public class AccountService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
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

        return new SignInResultDto { Succeeded = true, IsAdmin = await userManager.IsInRoleAsync(user, AppRoles.Admin) };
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
}
