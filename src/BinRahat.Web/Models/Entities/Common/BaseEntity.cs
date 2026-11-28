namespace BinRahat.Web.Models.Entities.Common;

/// <summary>
/// Base class for every business table. Nothing is ever hard-deleted:
/// "delete" sets <see cref="IsActive"/> to false.
/// </summary>
public abstract class BaseEntity : IAuditable
{
    public int Id { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
