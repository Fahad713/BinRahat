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

    /// <summary>
    /// Development: send JazzCash and Easypaisa payments to the store's own sandbox simulator page
    /// (/payments/simulator/{method}) instead of the provider, until sandbox merchant accounts exist.
    /// The simulator signs its answer exactly like the provider, so the real checks run.
    /// </summary>
    public bool UseSimulator { get; set; }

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
    /// <summary>Easypay sends the customer here after the confirm step, with the final status.</summary>
    public string CompletePath { get; set; } = "/payments/easypaisa/complete";
    public string SandboxConfirmUrl { get; set; } = "https://easypaystg.easypaisa.com.pk/easypay/Confirm.jsf";
    public string LiveConfirmUrl { get; set; } = "https://easypay.easypaisa.com.pk/easypay/Confirm.jsf";

    /// <summary>Transaction inquiry API: confirms a payment with Easypay before the order is marked paid.</summary>
    public string? AccountNumber { get; set; }
    public string? ApiUsername { get; set; }
    public string? ApiPassword { get; set; }
    public string SandboxInquiryUrl { get; set; } = "https://easypaystg.easypaisa.com.pk/easypay-service/rest/v4/inquire-transaction";
    public string LiveInquiryUrl { get; set; } = "https://easypay.easypaisa.com.pk/easypay-service/rest/v4/inquire-transaction";
    public int ExpiryHours { get; set; } = 24;
}
