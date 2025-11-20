namespace AICare.Application.DTOs.Roles;

/// <summary>
/// DTO for creating a new role
/// </summary>
public class CreateRoleDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; };
    public string? Permissions { get; set; };
    public bool IsActive { get; set; };
}
