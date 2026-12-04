namespace BinRahat.Web.Models.DTOs.Address;

/// <summary>A saved delivery address.</summary>
public class AddressDto : AddressEditDto
{
    public int Id { get; set; }
}

/// <summary>The address form.</summary>
public class AddressEditDto
{
    public string Label { get; set; } = "Home";
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string? Province { get; set; }
    public string? PostalCode { get; set; }
    public bool IsDefault { get; set; }
}
