namespace AICare.Application.DTOs.AIQuotas;

/// <summary>
/// DTO for creating a new aiquota
/// </summary>
public class CreateAIQuotaDto
{
    public Guid QuotaId { get; set; };
    public Guid? FacilityId { get; set; };
    public Guid? UserId { get; set; };
    public int TokenLimit { get; set; };
    public int TokensUsed { get; set; };
    public string ResetPeriod { get; set; } = string.Empty;
    public DateTime LastReset { get; set; };
}
