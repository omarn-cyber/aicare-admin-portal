namespace AICare.Application.DTOs.Facilities;

/// <summary>
/// Facility response DTO
/// </summary>
public class FacilityDto
{
    public Guid FacilityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Statistics
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int TotalWorkflows { get; set; }
}
