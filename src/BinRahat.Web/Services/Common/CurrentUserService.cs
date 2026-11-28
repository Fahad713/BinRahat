using System.Security.Claims;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Services.Common;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    /// <summary>Claim added at sign-in that holds the customer's full name.</summary>
    public const string FullNameClaim = "full_name";

    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public string? UserId => User?.FindFirstValue(ClaimTypes.NameIdentifier);
    public string? Email => User?.FindFirstValue(ClaimTypes.Email) ?? User?.Identity?.Name;
    public string? FullName => User?.FindFirstValue(FullNameClaim);
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;
    public bool IsInRole(string role) => User?.IsInRole(role) == true;

    public string AuditName =>
        httpContextAccessor.HttpContext is null ? "system"
        : IsAuthenticated ? Email ?? UserId ?? "user"
        : "guest";
}
