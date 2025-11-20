namespace AICare.Domain.Common;

/// <summary>
/// Base class for entities that support soft delete and audit trails
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    /// <summary>
    /// Soft delete flag
    /// </summary>
    public bool IsActive { get; set; } = true;
}
