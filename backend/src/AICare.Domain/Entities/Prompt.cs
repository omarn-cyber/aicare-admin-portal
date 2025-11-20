namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents an AI prompt template in the ACE Registry
/// </summary>
public class Prompt : AuditableEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid PromptId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Facility (tenant) this prompt belongs to (null = global)
    /// </summary>
    public Guid? FacilityId { get; set; }

    /// <summary>
    /// Prompt name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Prompt description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Prompt template with variables (e.g., "Summarize {{patientName}}'s condition")
    /// </summary>
    public string Template { get; set; } = string.Empty;

    /// <summary>
    /// JSON array of variable definitions
    /// </summary>
    public string? Variables { get; set; }

    /// <summary>
    /// Category for organization (e.g., "Clinical", "Administrative")
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// Language code (ISO 639-1, e.g., "en", "es")
    /// </summary>
    public string Language { get; set; } = "en";

    /// <summary>
    /// Version number for tracking changes
    /// </summary>
    public int Version { get; set; } = 1;

    // Navigation properties
    public virtual Facility? Facility { get; set; }
}
