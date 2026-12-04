using BinRahat.Web.Models.DTOs.Common;

namespace BinRahat.Web.Models.DTOs.Testimonial;

public class TestimonialAdminDto : TestimonialEditDto, IAuditedDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public class TestimonialEditDto
{
    public string CustomerName { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? PhotoUrl { get; set; }
    public int Rating { get; set; } = 5;
    public string Quote { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
