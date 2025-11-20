namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents a UIL integration configuration profile
/// </summary>
public class IntegrationProfile : AuditableEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid ProfileId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Facility (tenant) this profile belongs to (null = global)
    /// </summary>
    public Guid? FacilityId { get; set; }

    /// <summary>
    /// Action type identifier (e.g., "clinical_note_save")
    /// </summary>
    public string ActionType { get; set; } = string.Empty;

    /// <summary>
    /// Data type being integrated (e.g., "ClinicalNote")
    /// </summary>
    public string DataType { get; set; } = string.Empty;

    /// <summary>
    /// Target endpoint URL
    /// </summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>
    /// HTTP method (GET, POST, PUT, DELETE)
    /// </summary>
    public string Method { get; set; } = "POST";

    /// <summary>
    /// Authentication type (Bearer, ApiKey, Basic)
    /// </summary>
    public string AuthType { get; set; } = "Bearer";

    /// <summary>
    /// Additional headers (JSON object)
    /// </summary>
    public string? Headers { get; set; }

    /// <summary>
    /// Request timeout in milliseconds
    /// </summary>
    public int TimeoutMs { get; set; } = 30000;

    /// <summary>
    /// Retry policy configuration (JSON object)
    /// </summary>
    public string? RetryPolicy { get; set; }

    // Navigation properties
    public virtual Facility? Facility { get; set; }
    public virtual ICollection<FieldMapping> FieldMappings { get; set; } = new List<FieldMapping>();
}
