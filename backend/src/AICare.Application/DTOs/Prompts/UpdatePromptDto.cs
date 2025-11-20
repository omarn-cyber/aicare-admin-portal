namespace AICare.Application.DTOs.Prompts;

/// <summary>
/// DTO for updating an existing prompt
/// </summary>
public class UpdatePromptDto
{
    public Guid? FacilityId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? PromptText { get; set; }
    public string? Language { get; set; }
    public string? Version { get; set; }
    public bool? IsActive { get; set; }
}
