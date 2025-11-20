using AICare.Domain.Common;

namespace AICare.Domain.Entities;

/// <summary>
/// Universal Integration Layer (UIL) Connector - Represents an external API connection
/// </summary>
public class UILConnector : BaseEntity
{
    // ===== BASIC INFORMATION =====
    public string Name { get; private set; } = string.Empty;
    public string ApiType { get; private set; } = string.Empty; // REST, SOAP, FHIR, HL7, GraphQL
    public string BaseUrl { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Provider { get; private set; } = string.Empty; // Epic, Cerner, LabCorp, etc.
    
    // ===== AUTHENTICATION =====
    public string AuthType { get; private set; } = string.Empty; // OAuth2, APIKey, Basic, Certificate
    public string? EncryptedCredentials { get; private set; } // JSON, encrypted
    public string? TokenRefreshLogic { get; private set; } // For OAuth2
    
    // ===== TECHNICAL SPECIFICATIONS =====
    public List<APIEndpoint> Endpoints { get; private set; } = new();
    public string DefaultContentType { get; private set; } = "application/json";
    
    // ===== OPERATIONAL SETTINGS =====
    public int RateLimitPerHour { get; private set; }
    public int TimeoutSeconds { get; private set; } = 30;
    public int MaxRetries { get; private set; } = 3;
    public string RetryBackoffStrategy { get; private set; } = "Exponential"; // Linear, Exponential
    public bool CircuitBreakerEnabled { get; private set; } = true;
    
    // ===== COMPLIANCE =====
    public string DataClassification { get; private set; } = string.Empty; // PHI, PII, Public
    public bool AuditLoggingEnabled { get; private set; } = true;
    public string TLSVersion { get; private set; } = "TLS 1.2";
    public List<string> ComplianceTags { get; private set; } = new(); // HIPAA, GDPR, PDPL
    
    // ===== AI-ASSISTED DOCUMENTATION =====
    public string DocumentationSource { get; private set; } = "Manual"; // Upload, AI, Manual
    public string? OriginalSpecificationFile { get; private set; } // Stored file path
    public List<ChatMessage> AIConversationHistory { get; private set; } = new();
    public int CompletenessPercentage { get; private set; }
    public List<string> MissingFields { get; private set; } = new();
    public List<string> AISuggestions { get; private set; } = new();
    
    // ===== TESTING & VALIDATION =====
    public bool ConnectionTestPassed { get; private set; }
    public DateTime? LastTestedAt { get; private set; }
    public string? SampleRequest { get; private set; }
    public string? SampleResponse { get; private set; }
    public string? TestErrorMessage { get; private set; }
    
    // ===== CUSTOM PARAMETERS =====
    public List<CustomParameter> CustomParameters { get; private set; } = new();
    
    // ===== LIFECYCLE =====
    public string Status { get; private set; } = "Draft"; // Draft, Testing, Active, Deprecated
    public bool IsActive { get; private set; }

    private UILConnector() : base() { }

    public static UILConnector Create(
        string name,
        string apiType,
        string baseUrl,
        string description,
        string provider,
        string authType,
        string createdBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Connector name is required", nameof(name));

        if (string.IsNullOrWhiteSpace(apiType))
            throw new ArgumentException("API type is required", nameof(apiType));

        if (string.IsNullOrWhiteSpace(baseUrl))
            throw new ArgumentException("Base URL is required", nameof(baseUrl));

        if (string.IsNullOrWhiteSpace(authType))
            throw new ArgumentException("Auth type is required", nameof(authType));

        return new UILConnector
        {
            Name = name,
            ApiType = apiType,
            BaseUrl = baseUrl,
            Description = description,
            Provider = provider,
            AuthType = authType,
            Status = "Draft",
            IsActive = false,
            CreatedBy = createdBy,
            CompletenessPercentage = 0
        };
    }

    public void UpdateBasicInfo(
        string name,
        string apiType,
        string baseUrl,
        string description,
        string provider,
        string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Connector name is required", nameof(name));

        Name = name;
        ApiType = apiType;
        BaseUrl = baseUrl;
        Description = description;
        Provider = provider;
        SetUpdatedInfo(updatedBy);
    }

    public void UpdateAuthentication(
        string authType,
        string encryptedCredentials,
        string? tokenRefreshLogic,
        string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(authType))
            throw new ArgumentException("Auth type is required", nameof(authType));

        AuthType = authType;
        EncryptedCredentials = encryptedCredentials;
        TokenRefreshLogic = tokenRefreshLogic;
        SetUpdatedInfo(updatedBy);
    }

    public void AddEndpoint(APIEndpoint endpoint, string updatedBy)
    {
        if (endpoint == null)
            throw new ArgumentNullException(nameof(endpoint));

        Endpoints.Add(endpoint);
        SetUpdatedInfo(updatedBy);
    }

    public void RemoveEndpoint(string path, string method, string updatedBy)
    {
        var endpoint = Endpoints.FirstOrDefault(e => e.Path == path && e.Method == method);
        if (endpoint != null)
        {
            Endpoints.Remove(endpoint);
            SetUpdatedInfo(updatedBy);
        }
    }

    public void UpdateOperationalSettings(
        int rateLimitPerHour,
        int timeoutSeconds,
        int maxRetries,
        string retryBackoffStrategy,
        bool circuitBreakerEnabled,
        string updatedBy)
    {
        if (rateLimitPerHour <= 0)
            throw new ArgumentException("Rate limit must be greater than 0", nameof(rateLimitPerHour));

        if (timeoutSeconds <= 0)
            throw new ArgumentException("Timeout must be greater than 0", nameof(timeoutSeconds));

        RateLimitPerHour = rateLimitPerHour;
        TimeoutSeconds = timeoutSeconds;
        MaxRetries = maxRetries;
        RetryBackoffStrategy = retryBackoffStrategy;
        CircuitBreakerEnabled = circuitBreakerEnabled;
        SetUpdatedInfo(updatedBy);
    }

    public void UpdateCompliance(
        string dataClassification,
        bool auditLoggingEnabled,
        string tlsVersion,
        List<string> complianceTags,
        string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(dataClassification))
            throw new ArgumentException("Data classification is required", nameof(dataClassification));

        DataClassification = dataClassification;
        AuditLoggingEnabled = auditLoggingEnabled;
        TLSVersion = tlsVersion;
        ComplianceTags = complianceTags ?? new List<string>();
        SetUpdatedInfo(updatedBy);
    }

    public void SetDocumentationSource(string source, string? filePath, string updatedBy)
    {
        DocumentationSource = source;
        OriginalSpecificationFile = filePath;
        SetUpdatedInfo(updatedBy);
    }

    public void AddAIConversation(ChatMessage message, string updatedBy)
    {
        AIConversationHistory.Add(message);
        SetUpdatedInfo(updatedBy);
    }

    public void UpdateCompleteness(int percentage, List<string> missingFields, List<string> suggestions, string updatedBy)
    {
        CompletenessPercentage = Math.Clamp(percentage, 0, 100);
        MissingFields = missingFields ?? new List<string>();
        AISuggestions = suggestions ?? new List<string>();
        SetUpdatedInfo(updatedBy);
    }

    public void CalculateAndUpdateCompleteness(string updatedBy)
    {
        int totalFields = 20; // Total important fields for completeness
        int filledFields = 0;
        var missingFields = new List<string>();

        // Required fields (always counted)
        if (!string.IsNullOrWhiteSpace(Name)) filledFields++; else missingFields.Add("Name");
        if (!string.IsNullOrWhiteSpace(ApiType)) filledFields++; else missingFields.Add("ApiType");
        if (!string.IsNullOrWhiteSpace(BaseUrl)) filledFields++; else missingFields.Add("BaseUrl");
        if (!string.IsNullOrWhiteSpace(AuthType)) filledFields++; else missingFields.Add("AuthType");

        // Optional but important fields
        if (!string.IsNullOrWhiteSpace(Description)) filledFields++; else missingFields.Add("Description");
        if (!string.IsNullOrWhiteSpace(Provider)) filledFields++; else missingFields.Add("Provider");
        if (!string.IsNullOrWhiteSpace(EncryptedCredentials)) filledFields++; else missingFields.Add("Credentials");
        if (RateLimitPerHour > 0) filledFields++; else missingFields.Add("RateLimitPerHour");
        if (TimeoutSeconds > 0) filledFields++; else missingFields.Add("TimeoutSeconds");
        if (Endpoints != null && Endpoints.Any()) filledFields++; else missingFields.Add("Endpoints");
        if (!string.IsNullOrWhiteSpace(DocumentationSource)) filledFields++; else missingFields.Add("Documentation");
        if (!string.IsNullOrWhiteSpace(DataClassification)) filledFields++; else missingFields.Add("DataClassification");
        if (!string.IsNullOrWhiteSpace(TLSVersion)) filledFields++; else missingFields.Add("TLSVersion");
        if (MaxRetries > 0) filledFields++; else missingFields.Add("MaxRetries");
        if (!string.IsNullOrWhiteSpace(RetryBackoffStrategy)) filledFields++; else missingFields.Add("RetryBackoffStrategy");
        if (CircuitBreakerEnabled) filledFields++; else missingFields.Add("CircuitBreakerEnabled");
        if (AuditLoggingEnabled) filledFields++; else missingFields.Add("AuditLoggingEnabled");
        if (ComplianceTags != null && ComplianceTags.Any()) filledFields++; else missingFields.Add("ComplianceTags");
        if (!string.IsNullOrWhiteSpace(TokenRefreshLogic)) filledFields++; else missingFields.Add("TokenRefreshLogic");
        if (!string.IsNullOrWhiteSpace(OriginalSpecificationFile)) filledFields++; else missingFields.Add("OriginalSpecificationFile");

        int percentage = (int)Math.Round((double)filledFields / totalFields * 100);
        UpdateCompleteness(percentage, missingFields, new List<string>(), updatedBy);
    }

    public void RecordTestResult(
        bool passed,
        string? sampleRequest,
        string? sampleResponse,
        string? errorMessage,
        string updatedBy)
    {
        ConnectionTestPassed = passed;
        LastTestedAt = DateTime.UtcNow;
        SampleRequest = sampleRequest;
        SampleResponse = sampleResponse;
        TestErrorMessage = errorMessage;
        SetUpdatedInfo(updatedBy);
    }

    public void AddCustomParameter(CustomParameter parameter)
    {
        CustomParameters.Add(parameter);
    }

    public void RemoveCustomParameter(int parameterId)
    {
        var parameter = CustomParameters.FirstOrDefault(p => p.Id == parameterId);
        if (parameter != null)
        {
            CustomParameters.Remove(parameter);
        }
    }

    public void ClearCustomParameters()
    {
        CustomParameters.Clear();
    }

    public void MarkAsActive(string updatedBy)
    {
        if (CompletenessPercentage < 50)
            throw new InvalidOperationException("Cannot activate connector with less than 50% completeness");

        if (!ConnectionTestPassed)
            throw new InvalidOperationException("Cannot activate connector without successful connection test");

        Status = "Active";
        IsActive = true;
        SetUpdatedInfo(updatedBy);
    }

    public void MarkAsInactive(string updatedBy)
    {
        Status = "Inactive";
        IsActive = false;
        SetUpdatedInfo(updatedBy);
    }

    public void MarkAsDeprecated(string updatedBy)
    {
        Status = "Deprecated";
        IsActive = false;
        SetUpdatedInfo(updatedBy);
    }
}

/// <summary>
/// Represents an API endpoint within a UIL Connector
/// </summary>
public class APIEndpoint
{
    public string Path { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty; // GET, POST, PUT, DELETE
    public string Description { get; set; } = string.Empty;
    public string RequestSchema { get; set; } = string.Empty; // JSON Schema
    public string ResponseSchema { get; set; } = string.Empty; // JSON Schema
    public string ErrorSchema { get; set; } = string.Empty; // JSON Schema
    public List<string> RequiredParameters { get; set; } = new();
}

/// <summary>
/// Represents a chat message in AI conversation history
/// </summary>
public class ChatMessage
{
    public string Role { get; set; } = string.Empty; // User, Assistant, System
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
