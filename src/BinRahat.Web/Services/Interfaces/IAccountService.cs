using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Services.Interfaces;

/// <summary>Customer and admin sign-in, built on ASP.NET Identity.</summary>
public interface IAccountService
{
    Task<SignInResultDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
    /// <summary>Creates a customer, signs them in and returns the new user id.</summary>
    Task<ServiceResult<string>> RegisterCustomerAsync(RegisterDto dto, CancellationToken ct = default);
    Task LogoutAsync();
}
