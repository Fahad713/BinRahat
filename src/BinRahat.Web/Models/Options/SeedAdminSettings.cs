namespace BinRahat.Web.Models.Options;

/// <summary>
/// First admin account created on startup (section "SeedAdmin"). Set the password with
/// <c>dotnet user-secrets set "SeedAdmin:Password" "..."</c>; without it no admin is created.
/// </summary>
public class SeedAdminSettings
{
    public const string SectionName = "SeedAdmin";

    public string Email { get; set; } = "admin@binrahat.local";
    public string FullName { get; set; } = "Store Admin";
    public string? Password { get; set; }
}
