namespace AICare.Application.DTOs.Workflows;

/// <summary>
/// Workflow response DTO
/// </summary>
public class WorkflowDto
{
    public Guid WorkflowId { get; set; }
    public Guid? FacilityId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string Steps { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
