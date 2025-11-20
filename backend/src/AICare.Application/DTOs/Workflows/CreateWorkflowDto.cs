namespace AICare.Application.DTOs.Workflows;

/// <summary>
/// DTO for creating a new workflow
/// </summary>
public class CreateWorkflowDto
{
    public Guid? FacilityId { get; set; };
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; };
    public string Steps { get; set; } = string.Empty;
    public bool IsActive { get; set; };
}
