namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents a many-to-many mapping between users and roles
/// </summary>
public class UserRoleAssignment : BaseEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid AssignmentId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// User identifier (GUID)
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Role identifier (GUID)
    /// </summary>
    public Guid RoleId { get; set; }

    /// <summary>
    /// When the role was assigned
    /// </summary>
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Who assigned the role (GUID)
    /// </summary>
    public Guid? AssignedBy { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Role Role { get; set; } = null!;
}
