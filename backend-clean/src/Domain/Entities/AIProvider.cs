using AICare.Domain.Common;

namespace AICare.Domain.Entities;

public class AIProvider : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string ProviderType { get; private set; } = string.Empty; // OpenAI, Gemini, Claude, Azure, etc.
    public string? ApiEndpoint { get; private set; }
    public string? ApiKey { get; private set; }
    public string? ModelName { get; private set; }
    public decimal? Temperature { get; private set; }
    public int? MaxTokens { get; private set; }
    public string? AdditionalConfig { get; private set; } // JSON for provider-specific settings
    public bool IsActive { get; private set; }

    private AIProvider() : base() { }

    public static AIProvider Create(
        string name,
        string providerType,
        string createdBy,
        string? apiEndpoint = null,
        string? apiKey = null,
        string? modelName = null,
        decimal? temperature = null,
        int? maxTokens = null,
        string? additionalConfig = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Provider name is required", nameof(name));

        if (string.IsNullOrWhiteSpace(providerType))
            throw new ArgumentException("Provider type is required", nameof(providerType));

        if (temperature.HasValue && (temperature.Value < 0 || temperature.Value > 2))
            throw new ArgumentException("Temperature must be between 0 and 2", nameof(temperature));

        if (maxTokens.HasValue && maxTokens.Value <= 0)
            throw new ArgumentException("Max tokens must be positive", nameof(maxTokens));

        return new AIProvider
        {
            Name = name,
            ProviderType = providerType,
            ApiEndpoint = apiEndpoint,
            ApiKey = apiKey,
            ModelName = modelName,
            Temperature = temperature,
            MaxTokens = maxTokens,
            AdditionalConfig = additionalConfig,
            IsActive = true,
            CreatedBy = createdBy
        };
    }

    public void Update(
        string name,
        string? apiEndpoint,
        string? apiKey,
        string? modelName,
        decimal? temperature,
        int? maxTokens,
        string? additionalConfig,
        string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Provider name is required", nameof(name));

        if (temperature.HasValue && (temperature.Value < 0 || temperature.Value > 2))
            throw new ArgumentException("Temperature must be between 0 and 2", nameof(temperature));

        if (maxTokens.HasValue && maxTokens.Value <= 0)
            throw new ArgumentException("Max tokens must be positive", nameof(maxTokens));

        Name = name;
        ApiEndpoint = apiEndpoint;
        ApiKey = apiKey;
        ModelName = modelName;
        Temperature = temperature;
        MaxTokens = maxTokens;
        AdditionalConfig = additionalConfig;
        SetUpdatedInfo(updatedBy);
    }

    public void Activate(string updatedBy)
    {
        IsActive = true;
        SetUpdatedInfo(updatedBy);
    }

    public void Deactivate(string updatedBy)
    {
        IsActive = false;
        SetUpdatedInfo(updatedBy);
    }
}
