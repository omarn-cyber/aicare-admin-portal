namespace AICare.Application.DTOs.Users;

/// <summary>
/// DTO for updating an existing user
/// </summary>
public class UpdateUserDto
{
    public Guid UserId { get; set; }
    public string? Email { get; set; }
    public string? FullName { get; set; }
    public string? Password { get; set; }
    public bool? IsActive { get; set; }
    public List<Guid>? RoleIds { get; set; }
}
