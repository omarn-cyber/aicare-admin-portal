namespace AICare.Application.DTOs.TokenUsageLogs;

/// <summary>
/// DTO for updating an existing tokenusagelog
/// </summary>
public class UpdateTokenUsageLogDto
{
    public Guid? LogId { get; set; }
    public Guid? UserId { get; set; }
    public Guid? FacilityId { get; set; }
    public Guid? ProviderId { get; set; }
    public int? PromptTokens { get; set; }
    public int? CompletionTokens { get; set; }
    public int? TotalTokens { get; set; }
    public decimal? Cost { get; set; }
    public DateTime? Timestamp { get; set; }
}
