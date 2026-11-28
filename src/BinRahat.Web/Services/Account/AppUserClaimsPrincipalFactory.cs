using System.Security.Claims;
using BinRahat.Web.Models.Entities.Identity;
using BinRahat.Web.Services.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Account;

/// <summary>Adds the customer's full name to the sign-in cookie so the header can greet them.</summary>
public class AppUserClaimsPrincipalFactory(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(userManager, roleManager, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(CurrentUserService.FullNameClaim, user.FullName ?? string.Empty));
        return identity;
    }
}
