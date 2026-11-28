namespace BinRahat.Web.Models.ViewModels.Shared;

public class ErrorViewModel
{
    public int StatusCode { get; set; } = 500;
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
