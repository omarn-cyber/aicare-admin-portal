namespace AICare.Application.DTOs.AIQuotas;

/// <summary>
/// AIQuota response DTO
/// </summary>
public class AIQuotaDto
{
    public Guid QuotaId { get; set; }
    public Guid? FacilityId { get; set; }
    public Guid? UserId { get; set; }
    public int TokenLimit { get; set; }
    public int TokensUsed { get; set; }
    public string ResetPeriod { get; set; }
    public DateTime LastReset { get; set; }
}
