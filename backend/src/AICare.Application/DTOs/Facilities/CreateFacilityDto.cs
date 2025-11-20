namespace AICare.Application.DTOs.Facilities;

/// <summary>
/// DTO for creating a new facility
/// </summary>
public class CreateFacilityDto
{
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public bool IsActive { get; set; } = true;
}
