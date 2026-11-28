using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Customer and admin sign-in, built on ASP.NET Identity.</summary>
public interface IAccountService
{
    Task<SignInResultDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
    Task<ServiceResult> RegisterCustomerAsync(RegisterDto dto, CancellationToken ct = default);
    Task LogoutAsync();
}
