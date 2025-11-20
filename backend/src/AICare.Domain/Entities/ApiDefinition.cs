namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents an API definition in the UIL catalog
/// </summary>
public class ApiDefinition : AuditableEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid ApiDefinitionId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Facility (tenant) this API belongs to (null = global)
    /// </summary>
    public Guid? FacilityId { get; set; }

    /// <summary>
    /// API name (e.g., "Get Patient Demographics")
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// API description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Base URL (e.g., "https://api.example.com")
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Path template with variables (e.g., "/patients/{patientId}")
    /// </summary>
    public string PathTemplate { get; set; } = string.Empty;

    /// <summary>
    /// HTTP method (GET, POST, PUT, DELETE)
    /// </summary>
    public string Method { get; set; } = "GET";

    /// <summary>
    /// JSON schema for request validation
    /// </summary>
    public string? RequestSchema { get; set; }

    /// <summary>
    /// JSON schema for response validation
    /// </summary>
    public string? ResponseSchema { get; set; }

    /// <summary>
    /// Authentication type (Bearer, ApiKey, Basic)
    /// </summary>
    public string? AuthType { get; set; }

    // Navigation properties
    public virtual Facility? Facility { get; set; }
}
