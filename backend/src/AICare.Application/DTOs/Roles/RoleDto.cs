namespace AICare.Application.DTOs.Roles;

/// <summary>
/// Role response DTO
/// </summary>
public class RoleDto
{
    public Guid RoleId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string? Permissions { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
