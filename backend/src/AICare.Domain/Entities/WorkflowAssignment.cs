namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents a workflow assignment to a user or facility
/// </summary>
public class WorkflowAssignment : AuditableEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid AssignmentId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Workflow identifier
    /// </summary>
    public Guid WorkflowId { get; set; }

    /// <summary>
    /// User identifier (optional - can be facility-level)
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// Facility identifier (optional - can be user-level)
    /// </summary>
    public Guid? FacilityId { get; set; }

    /// <summary>
    /// When the workflow was assigned
    /// </summary>
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Who assigned the workflow
    /// </summary>
    public Guid? AssignedBy { get; set; }

    // Navigation properties
    public virtual Workflow Workflow { get; set; } = null!;
    public virtual User? User { get; set; }
    public virtual Facility? Facility { get; set; }
}
