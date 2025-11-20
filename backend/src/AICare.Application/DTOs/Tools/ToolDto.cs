namespace AICare.Application.DTOs.Tools;

/// <summary>
/// Tool response DTO
/// </summary>
public class ToolDto
{
    public Guid ToolId { get; set; }
    public Guid? FacilityId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string FunctionSchema { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
