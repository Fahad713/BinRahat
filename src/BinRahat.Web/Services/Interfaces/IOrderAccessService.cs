namespace BinRahat.Web.Services.Interfaces;

/// <summary>
/// Remembers (in a signed cookie) which orders this browser placed, so a guest can open their own
/// confirmation page but nobody can open someone else's by guessing an order number.
/// </summary>
public interface IOrderAccessService
{
    void Grant(string orderNumber);
    bool HasAccess(string orderNumber);
}

/// <summary>Reads and writes the guest cart cookie.</summary>
public interface ICartTokenStore
{
    Guid? Get();
    void Set(Guid token);
}
