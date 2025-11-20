using AICare.Domain.Enums;
namespace AICare.Application.DTOs.AuditLogs;

/// <summary>
/// DTO for creating a new auditlog
/// </summary>
public class CreateAuditLogDto
{
    public Guid LogId { get; set; }
    public AuditActionType ActionType { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public Guid UserId { get; set; }
    public Guid FacilityId { get; set; }
    public string? Changes { get; set; }
    public DateTime Timestamp { get; set; }
}
