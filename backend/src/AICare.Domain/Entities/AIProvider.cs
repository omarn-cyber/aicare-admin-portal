namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents an AI/LLM provider configuration
/// </summary>
public class AIProvider : AuditableEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid ProviderId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Facility (tenant) this provider belongs to (null = global)
    /// </summary>
    public Guid? FacilityId { get; set; }

    /// <summary>
    /// Provider name (OpenAI, Google, Azure, Anthropic, etc.)
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Encrypted API key
    /// </summary>
    public string ApiKeyEncrypted { get; set; } = string.Empty;

    /// <summary>
    /// API endpoint URL (optional - uses default if not specified)
    /// </summary>
    public string? Endpoint { get; set; }

    /// <summary>
    /// Model identifier (e.g., "gpt-4", "gemini-pro")
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// Temperature parameter (0.0 - 1.0)
    /// </summary>
    public decimal Temperature { get; set; } = 0.7m;

    /// <summary>
    /// Maximum tokens to generate
    /// </summary>
    public int MaxTokens { get; set; } = 1000;

    // Navigation properties
    public virtual Facility? Facility { get; set; }
}
