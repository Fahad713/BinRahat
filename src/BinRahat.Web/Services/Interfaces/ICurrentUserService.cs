namespace BinRahat.Web.Services.Interfaces;

/// <summary>Who is making the current request (used for CreatedBy/UpdatedBy and the header).</summary>
public interface ICurrentUserService
{
    string? UserId { get; }
    string? Email { get; }
    string? FullName { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);

    /// <summary>The value written to CreatedBy/UpdatedBy: the user's email, "guest" or "system".</summary>
    string AuditName { get; }
}
