namespace BinRahat.Web.Models.Options;

/// <summary>
/// SMS gateway settings (section "Sms"). <see cref="Provider"/> picks the sender:
/// "LogOnly" (development: messages are only logged) or "HttpGateway" (any Pakistani
/// SMS gateway with an HTTP API, configured by <see cref="ApiUrl"/>).
/// </summary>
public class SmsSettings
{
    public const string SectionName = "Sms";

    public string Provider { get; set; } = "LogOnly";
    public string? SenderId { get; set; }
    public string? ApiKey { get; set; }

    /// <summary>
    /// Gateway URL with placeholders: {apiKey}, {sender}, {to} (92XXXXXXXXXX) and {message} (URL-encoded).
    /// Example: https://gateway.example.pk/api/send?key={apiKey}&amp;from={sender}&amp;to={to}&amp;text={message}
    /// </summary>
    public string? ApiUrl { get; set; }

    /// <summary>GET or POST.</summary>
    public string HttpMethod { get; set; } = "GET";
}
