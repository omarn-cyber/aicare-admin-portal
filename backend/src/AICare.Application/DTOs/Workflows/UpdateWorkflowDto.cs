namespace AICare.Application.DTOs.Workflows;

/// <summary>
/// DTO for updating an existing workflow
/// </summary>
public class UpdateWorkflowDto
{
    public Guid? FacilityId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Steps { get; set; }
    public bool? IsActive { get; set; }
}
