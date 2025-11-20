namespace AICare.Application.DTOs.Prompts;

/// <summary>
/// Prompt response DTO
/// </summary>
public class PromptDto
{
    public Guid PromptId { get; set; }
    public Guid? FacilityId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string PromptText { get; set; }
    public string Language { get; set; }
    public string Version { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
