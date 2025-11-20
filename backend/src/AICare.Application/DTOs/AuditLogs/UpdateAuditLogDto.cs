using AICare.Domain.Enums;
namespace AICare.Application.DTOs.AuditLogs;

/// <summary>
/// DTO for updating an existing auditlog
/// </summary>
public class UpdateAuditLogDto
{
    public Guid? LogId { get; set; }
    public AuditActionType? ActionType { get; set; }
    public string? EntityType { get; set; }
    public Guid? EntityId { get; set; }
    public Guid? UserId { get; set; }
    public Guid? FacilityId { get; set; }
    public string? Changes { get; set; }
    public DateTime? Timestamp { get; set; }
}
