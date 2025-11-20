using AICare.Domain.Enums;

namespace AICare.Application.DTOs.Facilities;

public record FacilityDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Address { get; init; }
    public string? ContactEmail { get; init; }
    public string? ContactPhone { get; init; }
    public bool IsActive { get; init; }
    public FacilityType Type { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record CreateFacilityDto
{
    public string Name { get; init; } = string.Empty;
    public FacilityType Type { get; init; }
    public string? Description { get; init; }
    public string? Address { get; init; }
    public string? ContactEmail { get; init; }
    public string? ContactPhone { get; init; }
}

public record UpdateFacilityDto
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? Address { get; init; }
    public string? ContactEmail { get; init; }
    public string? ContactPhone { get; init; }
}
