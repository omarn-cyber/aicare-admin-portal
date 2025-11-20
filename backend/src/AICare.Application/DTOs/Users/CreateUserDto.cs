namespace AICare.Application.DTOs.Users;

/// <summary>
/// DTO for creating a new user
/// </summary>
public class CreateUserDto
{
    public Guid FacilityId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public List<Guid>? RoleIds { get; set; }
}
