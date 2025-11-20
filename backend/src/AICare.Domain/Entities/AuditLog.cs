namespace AICare.Domain.Entities;

/// <summary>
/// Represents an audit log entry for compliance and tracking
/// </summary>
public class AuditLog
{
    /// <summary>
    /// Internal database key (BIGINT for high volume)
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid LogId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// When the action occurred (UTC)
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User who performed the action
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// Facility (tenant) context
    /// </summary>
    public Guid? FacilityId { get; set; }

    /// <summary>
    /// Type of action (CREATE, UPDATE, DELETE, LOGIN, etc.)
    /// </summary>
    public string ActionType { get; set; } = string.Empty;

    /// <summary>
    /// Type of entity affected (User, Facility, Workflow, etc.)
    /// </summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>
    /// ID of the affected entity
    /// </summary>
    public Guid? EntityId { get; set; }

    /// <summary>
    /// State before change (JSON)
    /// </summary>
    public string? OldValue { get; set; }

    /// <summary>
    /// State after change (JSON)
    /// </summary>
    public string? NewValue { get; set; }

    /// <summary>
    /// Client IP address
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// Client user agent
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// Correlation ID for tracing related operations
    /// </summary>
    public Guid? CorrelationId { get; set; }

    // Navigation properties
    public virtual User? User { get; set; }
    public virtual Facility? Facility { get; set; }
}
