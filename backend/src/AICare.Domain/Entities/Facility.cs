namespace AICare.Domain.Entities;

using AICare.Domain.Common;

/// <summary>
/// Represents a healthcare facility (tenant) in the system
/// </summary>
public class Facility : AuditableEntity
{
    /// <summary>
    /// External identifier (GUID) - exposed in APIs
    /// </summary>
    public Guid FacilityId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Facility name (unique)
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Physical address/location
    /// </summary>
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// Primary contact email
    /// </summary>
    public string ContactEmail { get; set; } = string.Empty;

    /// <summary>
    /// Primary contact phone
    /// </summary>
    public string? ContactPhone { get; set; }

    // Navigation properties
    public virtual ICollection<User> Users { get; set; } = new List<User>();
    public virtual ICollection<Workflow> Workflows { get; set; } = new List<Workflow>();
    public virtual ICollection<ApiDefinition> ApiDefinitions { get; set; } = new List<ApiDefinition>();
    public virtual ICollection<IntegrationProfile> IntegrationProfiles { get; set; } = new List<IntegrationProfile>();
    public virtual ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();
    public virtual ICollection<Tool> Tools { get; set; } = new List<Tool>();
}
