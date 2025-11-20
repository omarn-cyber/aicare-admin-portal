namespace AICare.Application.DTOs.Tools;

/// <summary>
/// DTO for creating a new tool
/// </summary>
public class CreateToolDto
{
    public Guid? FacilityId { get; set; };
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; };
    public string FunctionSchema { get; set; } = string.Empty;
    public bool IsActive { get; set; };
}
