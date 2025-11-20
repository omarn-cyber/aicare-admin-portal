namespace AICare.Application.DTOs.UserRoleAssignments;

/// <summary>
/// DTO for updating an existing userroleassignment
/// </summary>
public class UpdateUserRoleAssignmentDto
{
    public Guid? AssignmentId { get; set; }
    public Guid? UserId { get; set; }
    public Guid? RoleId { get; set; }
    public DateTime? AssignedAt { get; set; }
    public Guid? AssignedBy { get; set; }
}
