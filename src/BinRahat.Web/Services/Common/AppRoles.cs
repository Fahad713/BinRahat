namespace BinRahat.Web.Services.Common;

/// <summary>
/// Sign-in roles. Customers shop; the three staff roles use the admin:
/// <list type="bullet">
/// <item><b>Admin</b>: everything, including settings, payment keys and staff accounts;</item>
/// <item><b>Manager</b>: catalog, orders, customers, marketing and content (no settings or staff);</item>
/// <item><b>Support</b>: orders, customers and review approval.</item>
/// </list>
/// </summary>
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Support = "Support";
    public const string Customer = "Customer";

    public static readonly string[] All = [Admin, Manager, Support, Customer];
    public static readonly string[] StaffRoles = [Admin, Manager, Support];

    // Comma lists for [Authorize(Roles = ...)].
    /// <summary>Anyone who can open the admin.</summary>
    public const string AnyStaff = Admin + "," + Manager + "," + Support;
    /// <summary>Catalog, marketing and content.</summary>
    public const string Editors = Admin + "," + Manager;

    public static bool IsStaffRole(string? role) => role is not null && StaffRoles.Contains(role);

    /// <summary>What each staff role can do, shown on the staff page.</summary>
    public static string Describe(string role) => role switch
    {
        Admin => "Everything, including settings, payment keys and staff accounts.",
        Manager => "Products, orders, customers, marketing and content. No settings or staff.",
        Support => "Orders, customers and review approval.",
        _ => "Shops on the store."
    };
}
