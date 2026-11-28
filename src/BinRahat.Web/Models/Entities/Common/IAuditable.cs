namespace BinRahat.Web.Models.Entities.Common;

/// <summary>
/// Audit and soft-delete columns shared by every table (including the Identity user).
/// Values are filled in automatically by <see cref="Data.Interceptors.AuditSaveChangesInterceptor"/>.
/// </summary>
public interface IAuditable
{
    bool IsActive { get; set; }
    DateTime CreatedAt { get; set; }
    string? CreatedBy { get; set; }
    DateTime? UpdatedAt { get; set; }
    string? UpdatedBy { get; set; }
}
