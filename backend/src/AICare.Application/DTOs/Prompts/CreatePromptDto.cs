namespace AICare.Application.DTOs.Prompts;

/// <summary>
/// DTO for creating a new prompt
/// </summary>
public class CreatePromptDto
{
    public Guid? FacilityId { get; set; };
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; };
    public string PromptText { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string Version { get; set; };
    public bool IsActive { get; set; };
}
