namespace AICare.Domain.Entities;

/// <summary>
/// Represents an LLM token usage log entry
/// </summary>
public class TokenUsageLog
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
    /// User who made the request
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Facility (tenant) context
    /// </summary>
    public Guid FacilityId { get; set; }

    /// <summary>
    /// AI provider used
    /// </summary>
    public Guid ProviderId { get; set; }

    /// <summary>
    /// Model identifier (e.g., "gpt-4", "gemini-pro")
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Tokens used in prompt
    /// </summary>
    public int PromptTokens { get; set; }

    /// <summary>
    /// Tokens used in completion
    /// </summary>
    public int CompletionTokens { get; set; }

    /// <summary>
    /// Total tokens used (prompt + completion)
    /// </summary>
    public int TotalTokens { get; set; }

    /// <summary>
    /// Estimated cost in USD
    /// </summary>
    public decimal? Cost { get; set; }

    /// <summary>
    /// When the request was made (UTC)
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Correlation ID for tracing
    /// </summary>
    public Guid? CorrelationId { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Facility Facility { get; set; } = null!;
    public virtual AIProvider Provider { get; set; } = null!;
}
