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
    public const string CookieName = "binrahat.orders";
    private const int MaxOrders = 10;

    private IDataProtector Protector => dataProtection.CreateProtector("BinRahat.OrderAccess");

    public void Grant(string orderNumber)
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null) return;

        var numbers = Read();
        numbers.Remove(orderNumber);
        numbers.Insert(0, orderNumber);
        if (numbers.Count > MaxOrders) numbers.RemoveRange(MaxOrders, numbers.Count - MaxOrders);

        context.Items[CookieName] = numbers;
        context.Response.Cookies.Append(CookieName, Protector.Protect(string.Join(',', numbers)), new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = context.Request.IsHttps,
            Expires = DateTimeOffset.UtcNow.AddDays(30)
        });
    }

    public bool HasAccess(string orderNumber) => Read().Contains(orderNumber, StringComparer.OrdinalIgnoreCase);

    private List<string> Read()
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null) return [];
        if (context.Items[CookieName] is List<string> fresh) return [.. fresh];

        var raw = context.Request.Cookies[CookieName];
        if (string.IsNullOrEmpty(raw)) return [];
        try
        {
            return Protector.Unprotect(raw).Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        }
        catch (CryptographicException)
        {
            return [];
        }
    }
}
