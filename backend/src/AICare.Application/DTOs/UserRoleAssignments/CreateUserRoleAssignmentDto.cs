namespace AICare.Application.DTOs.UserRoleAssignments;

/// <summary>
/// DTO for creating a new userroleassignment
/// </summary>
public class CreateUserRoleAssignmentDto
{
    public Guid AssignmentId { get; set; };
    public Guid UserId { get; set; };
    public Guid RoleId { get; set; };
    public DateTime AssignedAt { get; set; };
    public Guid AssignedBy { get; set; };
}
