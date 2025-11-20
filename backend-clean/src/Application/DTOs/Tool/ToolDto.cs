namespace AICare.Application.DTOs.Tool;

public record ToolDto(
    int Id,
    string Name,
    string Description,
    string ToolType,
    string? InputSchema,
    string? OutputSchema,
    string? Configuration,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record CreateToolDto(
    string Name,
    string Description,
    string ToolType,
    string? InputSchema,
    string? OutputSchema,
    string? Configuration
);

public record UpdateToolDto(
    string Name,
    string Description,
    string? InputSchema,
    string? OutputSchema,
    string? Configuration
);
