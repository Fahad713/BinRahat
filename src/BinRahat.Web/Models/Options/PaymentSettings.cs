namespace BinRahat.Web.Models.Options;

/// <summary>
/// Payment settings (section "Payments"). Each gateway can be switched on/off and runs in
/// sandbox mode until real merchant credentials are added (keep them in user-secrets).
/// To add a bank later (Meezan, UBL), add a settings class here and a new IPaymentGateway.
/// </summary>
public class PaymentSettings
{
    public const string SectionName = "Payments";

    /// <summary>Public base URL of the site, used to build gateway return URLs.</summary>
    public string SiteBaseUrl { get; set; } = "https://localhost:7222";

    public CashOnDeliverySettings CashOnDelivery { get; set; } = new();
    public JazzCashSettings JazzCash { get; set; } = new();
    public EasypaisaSettings Easypaisa { get; set; } = new();
}

public class CashOnDeliverySettings
{
    public bool Enabled { get; set; } = true;
    /// <summary>COD orders must be confirmed with an SMS code.</summary>
    public bool RequireOtp { get; set; } = true;
}

public class JazzCashSettings
{
    public bool Enabled { get; set; } = true;
    public bool Sandbox { get; set; } = true;
    public string? MerchantId { get; set; }
    public string? Password { get; set; }
    public string? IntegritySalt { get; set; }
    public string SandboxUrl { get; set; } = "https://sandbox.jazzcash.com.pk/CustomerPortal/transactionmanagement/merchantform/";
    public string LiveUrl { get; set; } = "https://payments.jazzcash.com.pk/CustomerPortal/transactionmanagement/merchantform/";
    public string ReturnPath { get; set; } = "/payments/jazzcash/return";
    public int ExpiryHours { get; set; } = 24;
}

public class EasypaisaSettings
{
    public bool Enabled { get; set; } = true;
    public bool Sandbox { get; set; } = true;
    public string? StoreId { get; set; }
    public string? HashKey { get; set; }
    public string SandboxUrl { get; set; } = "https://easypaystg.easypaisa.com.pk/easypay/Index.jsf";
    public string LiveUrl { get; set; } = "https://easypay.easypaisa.com.pk/easypay/Index.jsf";
    public string ReturnPath { get; set; } = "/payments/easypaisa/return";
    public int ExpiryHours { get; set; } = 24;
}
