namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents an AI tool or function definition
/// </summary>
public class Tool : AuditableEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid ToolId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Facility (tenant) this tool belongs to (null = global)
    /// </summary>
    public Guid? FacilityId { get; set; }

    /// <summary>
    /// Tool name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Tool description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Tool type (e.g., "API", "Function", "Integration")
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Tool configuration (JSON)
    /// </summary>
    public string? Config { get; set; }

    // Navigation properties
    public virtual Facility? Facility { get; set; }
}
