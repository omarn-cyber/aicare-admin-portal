namespace AICare.Application.DTOs.AIProvider;

public record AIProviderDto(
    int Id,
    string Name,
    string ProviderType,
    string? ApiEndpoint,
    string? ModelName,
    decimal? Temperature,
    int? MaxTokens,
    string? AdditionalConfig,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record CreateAIProviderDto(
    string Name,
    string ProviderType,
    string? ApiEndpoint,
    string? ApiKey,
    string? ModelName,
    decimal? Temperature,
    int? MaxTokens,
    string? AdditionalConfig
);

public record UpdateAIProviderDto(
    string Name,
    string? ApiEndpoint,
    string? ApiKey,
    string? ModelName,
    decimal? Temperature,
    int? MaxTokens,
    string? AdditionalConfig
);
