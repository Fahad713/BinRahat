namespace BinRahat.Web.Data.Configuration;

/// <summary>
/// Configuration values the admin saves under Settings (payment keys, email and SMS). It is added last, so a
/// value saved in the admin wins over appsettings.json and user-secrets; an empty value is not stored, so the
/// file value applies. <see cref="StoreConfigurationProvider.Replace"/> reloads it, and every
/// <c>IOptionsMonitor</c> (payment gateways, email, SMS) sees the new values at once, without a restart.
/// </summary>
public sealed class StoreConfigurationSource : IConfigurationSource
{
    public StoreConfigurationProvider Provider { get; } = new();

    public IConfigurationProvider Build(IConfigurationBuilder builder) => Provider;
}

public sealed class StoreConfigurationProvider : ConfigurationProvider
{
    /// <summary>Swaps in a new set of values ("Payments:JazzCash:MerchantId" → value) and tells listeners.</summary>
    public void Replace(IDictionary<string, string?> values)
    {
        Data = new Dictionary<string, string?>(values, StringComparer.OrdinalIgnoreCase);
        OnReload();
    }
}
