namespace BinRahat.Web.Models.Enums;

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Processing = 2,
    Shipped = 3,
    Delivered = 4,
    Cancelled = 5,
    Returned = 6
}

public enum PaymentStatus
{
    Unpaid = 0,
    Pending = 1,
    Paid = 2,
    Failed = 3,
    Refunded = 4
}

/// <summary>
/// Supported payment methods. To add a bank later (e.g. Meezan, UBL), add a value here
/// and a new <c>IPaymentGateway</c> implementation; nothing else needs to change.
/// </summary>
public enum PaymentMethod
{
    CashOnDelivery = 0,
    JazzCash = 1,
    Easypaisa = 2
}

public enum DiscountType
{
    Percentage = 0,
    FixedAmount = 1
}

public enum OtpPurpose
{
    CodOrderVerification = 0,
    PhoneVerification = 1
}

public enum NotificationChannel
{
    Email = 0,
    Sms = 1
}

public enum NotificationStatus
{
    Queued = 0,
    Sent = 1,
    Failed = 2,
    /// <summary>Not sent: provider not configured yet, so the message was only logged.</summary>
    Logged = 3
}

public enum ContentPageType
{
    General = 0,
    Policy = 1
}

/// <summary>Moments when the customer gets an order email and text message.</summary>
public enum OrderNotificationEvent
{
    Placed = 0,
    Confirmed = 1,
    Shipped = 2,
    Delivered = 3
}
