namespace AICare.Application.DTOs.IntegrationProfiles;

/// <summary>
/// DTO for updating an existing integrationprofile
/// </summary>
public class UpdateIntegrationProfileDto
{
    public Guid? ProfileId { get; set; }
    public Guid? FacilityId { get; set; }
    public string? ActionType { get; set; }
    public string? DataType { get; set; }
    public Guid? ApiDefinitionId { get; set; }
    public bool? IsActive { get; set; }
}
