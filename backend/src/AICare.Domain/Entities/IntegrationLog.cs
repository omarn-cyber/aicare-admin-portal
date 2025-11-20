namespace AICare.Domain.Entities;

/// <summary>
/// Represents a UIL integration execution log entry
/// </summary>
public class IntegrationLog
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
    /// Integration profile used (optional - may be deleted)
    /// </summary>
    public Guid? ProfileId { get; set; }

    /// <summary>
    /// Correlation ID for tracing
    /// </summary>
    public Guid CorrelationId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Action type executed
    /// </summary>
    public string ActionType { get; set; } = string.Empty;

    /// <summary>
    /// Request payload (JSON)
    /// </summary>
    public string? Request { get; set; }

    /// <summary>
    /// Response payload (JSON)
    /// </summary>
    public string? Response { get; set; }

    /// <summary>
    /// HTTP status code
    /// </summary>
    public int? StatusCode { get; set; }

    /// <summary>
    /// Execution duration in milliseconds
    /// </summary>
    public int Duration { get; set; }

    /// <summary>
    /// Whether the integration succeeded
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Error message if failed
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// When the integration was executed (UTC)
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User who triggered the integration
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// Facility (tenant) context
    /// </summary>
    public Guid? FacilityId { get; set; }

    // Navigation properties
    public virtual IntegrationProfile? Profile { get; set; }
    public virtual User? User { get; set; }
    public virtual Facility? Facility { get; set; }
}
