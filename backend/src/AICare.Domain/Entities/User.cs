namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents a system user with authentication credentials
/// </summary>
public class User : AuditableEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid UserId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Facility (tenant) this user belongs to
    /// </summary>
    public Guid FacilityId { get; set; }

    /// <summary>
    /// Unique username for login
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Unique email address
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// BCrypt hashed password
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// User's full name
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Last successful login timestamp
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    // Navigation properties
    public virtual Facility Facility { get; set; } = null!;
    public virtual ICollection<UserRoleAssignment> RoleAssignments { get; set; } = new List<UserRoleAssignment>();
    public virtual ICollection<WorkflowAssignment> WorkflowAssignments { get; set; } = new List<WorkflowAssignment>();
}
