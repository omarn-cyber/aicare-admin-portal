namespace AICare.Application.DTOs.FieldMappings;

/// <summary>
/// DTO for updating an existing fieldmapping
/// </summary>
public class UpdateFieldMappingDto
{
    public Guid? MappingId { get; set; }
    public Guid? ProfileId { get; set; }
    public string? SourceField { get; set; }
    public string? TargetField { get; set; }
    public string? TransformationRule { get; set; }
    public bool? IsRequired { get; set; }
}
