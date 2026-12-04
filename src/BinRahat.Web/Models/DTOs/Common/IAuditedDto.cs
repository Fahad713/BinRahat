namespace BinRahat.Web.Models.DTOs.Common;

/// <summary>A DTO that carries the soft-delete flag and audit columns (shown at the foot of admin forms).</summary>
public interface IAuditedDto
{
    int Id { get; }
    bool IsActive { get; }
    DateTime CreatedAt { get; }
    string? CreatedBy { get; }
    DateTime? UpdatedAt { get; }
    string? UpdatedBy { get; }
}
