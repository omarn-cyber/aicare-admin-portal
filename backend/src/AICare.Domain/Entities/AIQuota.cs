namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents an AI/LLM usage quota
/// </summary>
public class AIQuota : BaseEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid QuotaId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Facility (tenant) this quota applies to (optional)
    /// </summary>
    public Guid? FacilityId { get; set; }

    /// <summary>
    /// User this quota applies to (optional)
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// Quota type (Daily, Monthly, Total)
    /// </summary>
    public string QuotaType { get; set; } = "Monthly";

    /// <summary>
    /// Maximum tokens allowed
    /// </summary>
    public long MaxTokens { get; set; }

    /// <summary>
    /// Tokens used so far
    /// </summary>
    public long UsedTokens { get; set; } = 0;

    /// <summary>
    /// When the quota resets (for Daily/Monthly)
    /// </summary>
    public DateTime? ResetAt { get; set; }

    // Navigation properties
    public virtual Facility? Facility { get; set; }
    public virtual User? User { get; set; }
}
