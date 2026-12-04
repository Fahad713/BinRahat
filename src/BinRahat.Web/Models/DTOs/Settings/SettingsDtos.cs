namespace BinRahat.Web.Models.DTOs.Settings;

public enum IntegrationFieldKind
{
    Text,
    /// <summary>A password or key: stored encrypted, never shown again; empty keeps the saved one.</summary>
    Secret,
    Toggle,
    Number,
    Choice
}

/// <summary>One setting on the Payments or Email and SMS page, with its current value.</summary>
public class IntegrationFieldDto
{
    /// <summary>The configuration key, e.g. "Payments:JazzCash:MerchantId".</summary>
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public string? Help { get; set; }
    public IntegrationFieldKind Kind { get; set; }
    public List<string> Choices { get; set; } = [];
    /// <summary>Current value (never filled for secrets).</summary>
    public string? Value { get; set; }
    /// <summary>Secrets: whether a value is saved (here or in the server configuration).</summary>
    public bool IsSet { get; set; }
    /// <summary>Whether the value comes from this admin (true) or the server's configuration files (false).</summary>
    public bool SavedHere { get; set; }
}

public class IntegrationSettingsDto
{
    public string Section { get; set; } = string.Empty;
    public List<IntegrationFieldDto> Fields { get; set; } = [];
}

/// <summary>Store details, contact, social links and shipping (the Store and shipping page).</summary>
public class StoreSettingsEditDto
{
    public string StoreName { get; set; } = string.Empty;
    public string? FooterTagline { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactWhatsApp { get; set; }
    public string? ContactCity { get; set; }
    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? TikTokUrl { get; set; }
    public decimal ShippingFlatFee { get; set; }
    public decimal? ShippingFreeAbove { get; set; }
}
