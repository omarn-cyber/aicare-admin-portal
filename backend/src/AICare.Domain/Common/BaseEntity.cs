namespace AICare.Domain.Common;

/// <summary>
/// Base entity class implementing dual-identifier pattern
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Internal database primary key (auto-increment)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// External identifier exposed in APIs (GUID)
    /// </summary>
    public Guid ExternalId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Creation timestamp (UTC)
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last update timestamp (UTC)
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User who created this entity (GUID)
    /// </summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>
    /// User who last updated this entity (GUID)
    /// </summary>
    public Guid? UpdatedBy { get; set; }
}
