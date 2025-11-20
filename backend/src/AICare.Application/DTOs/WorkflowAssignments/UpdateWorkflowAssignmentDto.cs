namespace AICare.Application.DTOs.WorkflowAssignments;

/// <summary>
/// DTO for updating an existing workflowassignment
/// </summary>
public class UpdateWorkflowAssignmentDto
{
    public Guid? AssignmentId { get; set; }
    public Guid? WorkflowId { get; set; }
    public Guid? UserId { get; set; }
    public Guid? FacilityId { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? AssignedAt { get; set; }
}
