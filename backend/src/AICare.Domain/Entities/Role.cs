namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents a role definition for role-based access control (RBAC)
/// </summary>
public class Role : BaseEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid RoleId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Role name (e.g., "GlobalAdmin", "Doctor", "Nurse")
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Role description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// JSON array of permission strings (e.g., ["users.read", "users.write"])
    /// </summary>
    public string? Permissions { get; set; }

    /// <summary>
    /// System roles cannot be deleted
    /// </summary>
    public bool IsSystem { get; set; } = false;

    // Navigation properties
    public virtual ICollection<UserRoleAssignment> UserAssignments { get; set; } = new List<UserRoleAssignment>();
}
