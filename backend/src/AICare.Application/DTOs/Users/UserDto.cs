namespace AICare.Application.DTOs.Users;

/// <summary>
/// User response DTO
/// </summary>
public class UserDto
{
    public Guid UserId { get; set; }
    public Guid FacilityId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public string? FacilityName { get; set; }
    public List<string> Roles { get; set; } = new List<string>();
}
