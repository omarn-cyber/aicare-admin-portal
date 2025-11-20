namespace AICare.Application.DTOs.AIProviders;

/// <summary>
/// DTO for creating a new aiprovider
/// </summary>
public class CreateAIProviderDto
{
    public Guid ProviderId { get; set; };
    public Guid? FacilityId { get; set; };
    public Guid? UserId { get; set; };
    public string ProviderName { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public decimal? Temperature { get; set; };
    public int? MaxTokens { get; set; };
    public bool IsActive { get; set; };
}
