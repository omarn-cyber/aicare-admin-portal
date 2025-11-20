namespace AICare.Application.DTOs.AIProviders;

/// <summary>
/// AIProvider response DTO
/// </summary>
public class AIProviderDto
{
    public Guid ProviderId { get; set; }
    public Guid? FacilityId { get; set; }
    public Guid? UserId { get; set; }
    public string ProviderName { get; set; }
    public string ApiKey { get; set; }
    public string Model { get; set; }
    public decimal? Temperature { get; set; }
    public int? MaxTokens { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
