using System.Security.Cryptography;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.DataProtection;

namespace BinRahat.Web.Services.Common;

/// <inheritdoc cref="ICartTokenStore"/>
public class CartTokenStore(IHttpContextAccessor httpContextAccessor) : ICartTokenStore
{
    public const string CookieName = "binrahat.cart";

    public Guid? Get()
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null) return null;
        // A token set earlier in this same request wins over the incoming cookie.
        if (context.Items[CookieName] is Guid fresh) return fresh;
        return Guid.TryParse(context.Request.Cookies[CookieName], out var token) ? token : null;
    }

    public void Set(Guid token)
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null) return;
        context.Items[CookieName] = token;
        context.Response.Cookies.Append(CookieName, token.ToString("N"), new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = context.Request.IsHttps,
            Expires = DateTimeOffset.UtcNow.AddDays(30)
        });
    }
}

/// <inheritdoc cref="IOrderAccessService"/>
public class OrderAccessService(IHttpContextAccessor httpContextAccessor, IDataProtectionProvider dataProtection) : IOrderAccessService
{
    /// <summary>
    /// One small signed cookie per order ("binrahat.o.BR...."). Writing one never touches the others, which
    /// matters on a payment provider's cross-site return POST, where the browser does not send our cookies.
    /// </summary>
    public const string CookiePrefix = "binrahat.o.";

    private IDataProtector Protector => dataProtection.CreateProtector("BinRahat.OrderAccess");

    private static string CookieName(string orderNumber) => CookiePrefix + orderNumber.Trim().ToUpperInvariant();

    public void Grant(string orderNumber)
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null || string.IsNullOrWhiteSpace(orderNumber)) return;

        var name = CookieName(orderNumber);
        context.Items[name] = true;
        context.Response.Cookies.Append(name, Protector.Protect(name), new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = context.Request.IsHttps,
            Expires = DateTimeOffset.UtcNow.AddDays(30)
        });
    }

    public bool HasAccess(string orderNumber)
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null || string.IsNullOrWhiteSpace(orderNumber)) return false;

        var name = CookieName(orderNumber);
        if (context.Items[name] is true) return true;

        var raw = context.Request.Cookies[name];
        if (string.IsNullOrEmpty(raw)) return false;
        try
        {
            return Protector.Unprotect(raw) == name;
        }
        catch (CryptographicException)
        {
            return false;
        }
    }
}
