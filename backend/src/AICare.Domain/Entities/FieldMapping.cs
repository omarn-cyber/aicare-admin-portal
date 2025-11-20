namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents a field-level data transformation mapping
/// </summary>
public class FieldMapping : BaseEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid MappingId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Integration profile this mapping belongs to
    /// </summary>
    public Guid ProfileId { get; set; }

    /// <summary>
    /// Source field name
    /// </summary>
    public string SourceField { get; set; } = string.Empty;

    /// <summary>
    /// Target field name
    /// </summary>
    public string TargetField { get; set; } = string.Empty;

    /// <summary>
    /// Transformation expression (e.g., "formatDate(yyyy-MM-dd)")
    /// </summary>
    public string? Transformation { get; set; }

    /// <summary>
    /// Whether this field is required
    /// </summary>
    public bool Required { get; set; } = false;

    /// <summary>
    /// Default value if source is null/missing
    /// </summary>
    public string? DefaultValue { get; set; }

    // Navigation properties
    public virtual IntegrationProfile Profile { get; set; } = null!;
}
