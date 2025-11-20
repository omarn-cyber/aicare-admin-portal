namespace AICare.Application.DTOs.ApiDefinitions;

/// <summary>
/// ApiDefinition response DTO
/// </summary>
public class ApiDefinitionDto
{
    public Guid ApiDefinitionId { get; set; }
    public Guid? FacilityId { get; set; }
    public string Name { get; set; }
    public string BaseUrl { get; set; }
    public string PathTemplate { get; set; }
    public AICare.Domain.Enums.HttpMethod Method { get; set; }
    public AICare.Domain.Enums.AuthType AuthType { get; set; }
    public string? AuthConfig { get; set; }
    public string? Headers { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
