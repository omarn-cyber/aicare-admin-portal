namespace AICare.Application.DTOs.Prompt;

public record PromptDto(
    int Id,
    string Name,
    string Description,
    string PromptText,
    string? Variables,
    string? Metadata,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record CreatePromptDto(
    string Name,
    string Description,
    string PromptText,
    string? Variables,
    string? Metadata
);

public record UpdatePromptDto(
    string Name,
    string Description,
    string PromptText,
    string? Variables,
    string? Metadata
);
