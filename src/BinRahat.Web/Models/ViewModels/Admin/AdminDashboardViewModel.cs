namespace BinRahat.Web.Models.ViewModels.Admin;

public class AdminDashboardViewModel
{
    public string AdminName { get; set; } = string.Empty;
    public int CategoryCount { get; set; }
    public int ProductCount { get; set; }
    public int OrderCount { get; set; }
    public int SubscriberCount { get; set; }
    public List<string> PaymentMethods { get; set; } = [];
}
