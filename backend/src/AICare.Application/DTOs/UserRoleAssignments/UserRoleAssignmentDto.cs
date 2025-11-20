namespace AICare.Application.DTOs.UserRoleAssignments;

/// <summary>
/// UserRoleAssignment response DTO
/// </summary>
public class UserRoleAssignmentDto
{
    public Guid AssignmentId { get; set; }
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public DateTime AssignedAt { get; set; }
    public Guid AssignedBy { get; set; }
}
