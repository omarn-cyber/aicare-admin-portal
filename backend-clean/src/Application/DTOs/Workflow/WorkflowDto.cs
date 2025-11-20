namespace AICare.Application.DTOs.Workflow;

public record WorkflowDto(
    int Id,
    string Name,
    string Description,
    string? Definition,
    string? InputSchema,
    string? OutputSchema,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record CreateWorkflowDto(
    string Name,
    string Description,
    string? Definition,
    string? InputSchema,
    string? OutputSchema
);

public record UpdateWorkflowDto(
    string Name,
    string Description,
    string? Definition,
    string? InputSchema,
    string? OutputSchema
);
