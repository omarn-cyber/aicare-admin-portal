namespace AICare.Application.DTOs.ApiDefinitions;

/// <summary>
/// DTO for creating a new apidefinition
/// </summary>
public class CreateApiDefinitionDto
{
    public Guid? FacilityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string PathTemplate { get; set; } = string.Empty;
    public AICare.Domain.Enums.HttpMethod Method { get; set; }
    public AICare.Domain.Enums.AuthType AuthType { get; set; }
    public string? AuthConfig { get; set; }
    public string? Headers { get; set; }
    public bool IsActive { get; set; }
}
