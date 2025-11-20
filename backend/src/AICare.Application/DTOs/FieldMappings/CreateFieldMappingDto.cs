namespace AICare.Application.DTOs.FieldMappings;

/// <summary>
/// DTO for creating a new fieldmapping
/// </summary>
public class CreateFieldMappingDto
{
    public Guid MappingId { get; set; };
    public Guid ProfileId { get; set; };
    public string SourceField { get; set; } = string.Empty;
    public string TargetField { get; set; } = string.Empty;
    public string? TransformationRule { get; set; };
    public bool IsRequired { get; set; };
}
