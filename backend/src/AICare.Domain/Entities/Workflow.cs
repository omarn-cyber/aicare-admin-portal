namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents a workflow definition
/// </summary>
public class Workflow : AuditableEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid WorkflowId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Facility (tenant) this workflow belongs to (null = global)
    /// </summary>
    public Guid? FacilityId { get; set; }

    /// <summary>
    /// Workflow name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Workflow description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Workflow definition (JSON with nodes and edges)
    /// </summary>
    public string? Definition { get; set; }

    /// <summary>
    /// Category for organization
    /// </summary>
    public string? Category { get; set; }

    // Navigation properties
    public virtual Facility? Facility { get; set; }
    public virtual ICollection<WorkflowAssignment> Assignments { get; set; } = new List<WorkflowAssignment>();
}
