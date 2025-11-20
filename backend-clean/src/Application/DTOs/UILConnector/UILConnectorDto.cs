namespace AICare.Application.DTOs.UILConnector;

using AICare.Application.DTOs.CustomParameter;

public class UILConnectorDto
{
    public int Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ApiType { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string AuthType { get; set; } = string.Empty;
    public string DefaultContentType { get; set; } = string.Empty;
    public int RateLimitPerHour { get; set; }
    public int TimeoutSeconds { get; set; }
    public int MaxRetries { get; set; }
    public string RetryBackoffStrategy { get; set; } = string.Empty;
    public bool CircuitBreakerEnabled { get; set; }
    public string DataClassification { get; set; } = string.Empty;
    public bool AuditLoggingEnabled { get; set; }
    public string TLSVersion { get; set; } = string.Empty;
    public List<string> ComplianceTags { get; set; } = new();
    public string DocumentationSource { get; set; } = string.Empty;
    public int CompletenessPercentage { get; set; }
    public List<string> MissingFields { get; set; } = new();
    public List<string> AISuggestions { get; set; } = new();
    public bool ConnectionTestPassed { get; set; }
    public DateTime? LastTestedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<APIEndpointDto> Endpoints { get; set; } = new();
    public List<CustomParameterDto> CustomParameters { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string? UpdatedBy { get; set; }
}

public class APIEndpointDto
{
    public string Path { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RequestSchema { get; set; } = string.Empty;
    public string ResponseSchema { get; set; } = string.Empty;
    public string ErrorSchema { get; set; } = string.Empty;
    public List<string> RequiredParameters { get; set; } = new();
}

public class CreateUILConnectorDto
{
    public string Name { get; set; } = string.Empty;
    public string ApiType { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string AuthType { get; set; } = string.Empty;
    public string? EncryptedCredentials { get; set; }
    public string? TokenRefreshLogic { get; set; }
    public string? DefaultContentType { get; set; }
    public int? RateLimitPerHour { get; set; }
    public int? TimeoutSeconds { get; set; }
    public int? MaxRetries { get; set; }
    public string? RetryBackoffStrategy { get; set; }
    public bool? CircuitBreakerEnabled { get; set; }
    public string? DataClassification { get; set; }
    public bool? AuditLoggingEnabled { get; set; }
    public string? TLSVersion { get; set; }
    public List<string>? ComplianceTags { get; set; }
    public string? DocumentationSource { get; set; }
    public List<APIEndpointDto>? Endpoints { get; set; }
    public List<CreateCustomParameterDto>? CustomParameters { get; set; }
}

public class UpdateUILConnectorDto
{
    public string? Name { get; set; }
    public string? ApiType { get; set; }
    public string? BaseUrl { get; set; }
    public string? Description { get; set; }
    public string? Provider { get; set; }
    public string? AuthType { get; set; }
    public string? EncryptedCredentials { get; set; }
    public string? TokenRefreshLogic { get; set; }
    public string? DefaultContentType { get; set; }
    public int? RateLimitPerHour { get; set; }
    public int? TimeoutSeconds { get; set; }
    public int? MaxRetries { get; set; }
    public string? RetryBackoffStrategy { get; set; }
    public bool? CircuitBreakerEnabled { get; set; }
    public string? DataClassification { get; set; }
    public bool? AuditLoggingEnabled { get; set; }
    public string? TLSVersion { get; set; }
    public List<string>? ComplianceTags { get; set; }
    public string? DocumentationSource { get; set; }
    public List<APIEndpointDto>? Endpoints { get; set; }
    public List<CreateCustomParameterDto>? CustomParameters { get; set; }
}

public class TestConnectionDto
{
    public string? TestEndpoint { get; set; }
    public string? TestMethod { get; set; }
    public string? TestPayload { get; set; }
}

public class TestConnectionResultDto
{
    public bool Success { get; set; }
    public int? StatusCode { get; set; }
    public string? Response { get; set; }
    public string? ErrorMessage { get; set; }
    public int ResponseTimeMs { get; set; }
}
