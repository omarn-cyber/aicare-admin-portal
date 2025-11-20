namespace AICare.Application.DTOs.IntegrationProfiles;

/// <summary>
/// IntegrationProfile response DTO
/// </summary>
public class IntegrationProfileDto
{
    public Guid ProfileId { get; set; }
    public Guid? FacilityId { get; set; }
    public string ActionType { get; set; }
    public string DataType { get; set; }
    public Guid ApiDefinitionId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
