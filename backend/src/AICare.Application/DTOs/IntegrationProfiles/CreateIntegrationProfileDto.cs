namespace AICare.Application.DTOs.IntegrationProfiles;

/// <summary>
/// DTO for creating a new integrationprofile
/// </summary>
public class CreateIntegrationProfileDto
{
    public Guid ProfileId { get; set; };
    public Guid? FacilityId { get; set; };
    public string ActionType { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public Guid ApiDefinitionId { get; set; };
    public bool IsActive { get; set; };
}
