namespace AICare.Application.DTOs.Facilities;

/// <summary>
/// DTO for updating an existing facility
/// </summary>
public class UpdateFacilityDto
{
    public string? Name { get; set; }
    public string? Location { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public bool? IsActive { get; set; }
}
