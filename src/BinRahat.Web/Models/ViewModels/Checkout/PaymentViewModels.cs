namespace BinRahat.Web.Models.ViewModels.Checkout;

/// <summary>Why a page auto-posts a form, which decides the words shown while it does.</summary>
public enum AutoPostKind
{
    /// <summary>The store sends the customer to the payment provider.</summary>
    ToProvider = 0,
    /// <summary>The provider needs one more step (Easypaisa confirm).</summary>
    ProviderConfirm = 1,
    /// <summary>The provider (or the simulator) sends the customer back to the store.</summary>
    BackToStore = 2
}

/// <summary>A form the browser posts on its own (to JazzCash, Easypaisa, or back to the store).</summary>
public class AutoPostFormViewModel
{
    public AutoPostKind Kind { get; set; }
    public string Url { get; set; } = string.Empty;
    public Dictionary<string, string> Fields { get; set; } = [];
    /// <summary>"JazzCash" or "Easypaisa".</summary>
    public string ProviderName { get; set; } = string.Empty;
    public bool IsSandbox { get; set; }
}

/// <summary>/checkout/pay/{orderNumber} when the payment could not be started.</summary>
public class PaymentProblemViewModel
{
    public string? OrderNumber { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool CanRetry { get; set; }
    public bool CanPayCash { get; set; }
}

/// <summary>Development payment simulator: the fake provider page.</summary>
public class PaymentSimulatorPageViewModel
{
    public string MethodName { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public string? OrderNumber { get; set; }
    public string AmountText { get; set; } = string.Empty;
    public bool SignatureValid { get; set; }
    public bool ReturnUrlAllowed { get; set; }
    public bool CanAnswer { get; set; }
    /// <summary>Where Pay / Decline post (the simulator's own answer endpoint).</summary>
    public string AnswerUrl { get; set; } = string.Empty;
    /// <summary>The fields exactly as the store posted them, sent back as hidden inputs.</summary>
    public Dictionary<string, string> Fields { get; set; } = [];
}
