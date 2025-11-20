namespace AICare.Application.DTOs.WorkflowAssignments;

/// <summary>
/// DTO for creating a new workflowassignment
/// </summary>
public class CreateWorkflowAssignmentDto
{
    public Guid AssignmentId { get; set; };
    public Guid WorkflowId { get; set; };
    public Guid? UserId { get; set; };
    public Guid? FacilityId { get; set; };
    public bool IsActive { get; set; };
    public DateTime AssignedAt { get; set; };
}
