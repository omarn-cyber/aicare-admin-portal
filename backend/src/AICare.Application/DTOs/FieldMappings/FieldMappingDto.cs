namespace AICare.Application.DTOs.FieldMappings;

/// <summary>
/// FieldMapping response DTO
/// </summary>
public class FieldMappingDto
{
    public Guid MappingId { get; set; }
    public Guid ProfileId { get; set; }
    public string SourceField { get; set; }
    public string TargetField { get; set; }
    public string? TransformationRule { get; set; }
    public bool IsRequired { get; set; }
}
