namespace AICare.Application.DTOs.IntegrationLogs;

/// <summary>
/// DTO for creating a new integrationlog
/// </summary>
public class CreateIntegrationLogDto
{
    public Guid LogId { get; set; };
    public Guid ProfileId { get; set; };
    public Guid ApiDefinitionId { get; set; };
    public string? RequestPayload { get; set; };
    public string? ResponsePayload { get; set; };
    public int StatusCode { get; set; };
    public bool IsSuccess { get; set; };
    public string? ErrorMessage { get; set; };
    public int ExecutionTime { get; set; };
    public DateTime Timestamp { get; set; };
}
