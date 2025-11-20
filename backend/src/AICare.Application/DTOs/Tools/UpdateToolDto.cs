namespace AICare.Application.DTOs.Tools;

/// <summary>
/// DTO for updating an existing tool
/// </summary>
public class UpdateToolDto
{
    public Guid? FacilityId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? FunctionSchema { get; set; }
    public bool? IsActive { get; set; }
}
