using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Models.DTOs.CatalogAttribute;

/// <summary>An option preset (e.g. Size: S, M, L) as the admin sees it.</summary>
public class CatalogAttributeDto : IAuditedDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public List<CatalogAttributeValueDto> Values { get; set; } = [];
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public class CatalogAttributeValueDto
{
    public string Value { get; set; } = string.Empty;
    public string? ColorHex { get; set; }
}

/// <summary>The attribute form. Values are typed as text: "Black #1C1A18, Tan #B38F55" (comma or one per line).</summary>
public class CatalogAttributeEditDto
{
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string ValuesText { get; set; } = string.Empty;
}
