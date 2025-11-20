using AutoMapper;
using AICare.Application.DTOs.UILConnector;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;
using System.Net.Http;

namespace AICare.Application.Services.Implementations;

public class UILConnectorService : IUILConnectorService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly HttpClient _httpClient;

    public UILConnectorService(IUnitOfWork unitOfWork, IMapper mapper, IHttpClientFactory httpClientFactory)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _httpClient = httpClientFactory.CreateClient();
    }

    public async Task<IEnumerable<UILConnectorDto>> GetAllAsync()
    {
        var connectors = await _unitOfWork.UILConnectors.GetAllAsync();
        return _mapper.Map<IEnumerable<UILConnectorDto>>(connectors);
    }

    public async Task<UILConnectorDto?> GetByIdAsync(int id)
    {
        var connector = await _unitOfWork.UILConnectors.GetByIdAsync(id);
        return connector == null ? null : _mapper.Map<UILConnectorDto>(connector);
    }

    public async Task<UILConnectorDto?> GetByExternalIdAsync(string externalId)
    {
        if (!Guid.TryParse(externalId, out var guid))
            return null;

        var connector = await _unitOfWork.UILConnectors.GetByExternalIdAsync(guid);
        return connector == null ? null : _mapper.Map<UILConnectorDto>(connector);
    }

    public async Task<UILConnectorDto> CreateAsync(CreateUILConnectorDto dto, string createdBy)
    {
        var connector = UILConnector.Create(
            dto.Name,
            dto.ApiType,
            dto.BaseUrl,
            dto.Description,
            dto.Provider,
            dto.AuthType,
            createdBy
        );

        // Set optional fields if provided
        if (!string.IsNullOrEmpty(dto.EncryptedCredentials))
        {
            connector.UpdateAuthentication(
                dto.AuthType,
                dto.EncryptedCredentials,
                dto.TokenRefreshLogic,
                createdBy
            );
        }

        if (dto.RateLimitPerHour.HasValue && dto.RateLimitPerHour > 0)
        {
            connector.UpdateOperationalSettings(
                dto.RateLimitPerHour.Value,
                dto.TimeoutSeconds ?? 30,
                dto.MaxRetries ?? 3,
                dto.RetryBackoffStrategy ?? "Exponential",
                dto.CircuitBreakerEnabled ?? true,
                createdBy
            );
        }

        if (!string.IsNullOrEmpty(dto.DataClassification))
        {
            connector.UpdateCompliance(
                dto.DataClassification,
                dto.AuditLoggingEnabled ?? true,
                dto.TLSVersion ?? "TLS 1.2",
                dto.ComplianceTags ?? new List<string>(),
                createdBy
            );
        }

        if (dto.Endpoints != null && dto.Endpoints.Any())
        {
            foreach (var endpointDto in dto.Endpoints)
            {
                var endpoint = _mapper.Map<APIEndpoint>(endpointDto);
                connector.AddEndpoint(endpoint, createdBy);
            }
        }

        if (!string.IsNullOrEmpty(dto.DocumentationSource))
        {
            connector.SetDocumentationSource(dto.DocumentationSource, null, createdBy);
        }

        // Calculate completeness percentage based on filled fields
        connector.CalculateAndUpdateCompleteness(createdBy);

        await _unitOfWork.UILConnectors.AddAsync(connector);
        await _unitOfWork.SaveChangesAsync();

        // Add custom parameters after connector is saved (so we have the ID)
        if (dto.CustomParameters != null && dto.CustomParameters.Any())
        {
            foreach (var paramDto in dto.CustomParameters)
            {
                var parameter = CustomParameter.Create(
                    connector.Id,
                    paramDto.Name,
                    paramDto.Value,
                    paramDto.Location,
                    paramDto.Required,
                    paramDto.Description,
                    createdBy
                );
                connector.AddCustomParameter(parameter);
            }
            await _unitOfWork.SaveChangesAsync();
        }

        return _mapper.Map<UILConnectorDto>(connector);
    }

    public async Task<UILConnectorDto> UpdateAsync(int id, UpdateUILConnectorDto dto, string updatedBy)
    {
        var connector = await _unitOfWork.UILConnectors.GetByIdAsync(id);
        if (connector == null)
            throw new KeyNotFoundException($"UIL Connector with ID {id} not found");

        // Update basic info if provided
        if (!string.IsNullOrEmpty(dto.Name) || !string.IsNullOrEmpty(dto.ApiType))
        {
            connector.UpdateBasicInfo(
                dto.Name ?? connector.Name,
                dto.ApiType ?? connector.ApiType,
                dto.BaseUrl ?? connector.BaseUrl,
                dto.Description ?? connector.Description,
                dto.Provider ?? connector.Provider,
                updatedBy
            );
        }

        // Update authentication if provided
        if (!string.IsNullOrEmpty(dto.AuthType) || !string.IsNullOrEmpty(dto.EncryptedCredentials))
        {
            connector.UpdateAuthentication(
                dto.AuthType ?? connector.AuthType,
                dto.EncryptedCredentials ?? connector.EncryptedCredentials,
                dto.TokenRefreshLogic,
                updatedBy
            );
        }

        // Update operational settings if provided
        if (dto.RateLimitPerHour.HasValue)
        {
            connector.UpdateOperationalSettings(
                dto.RateLimitPerHour.Value,
                dto.TimeoutSeconds ?? connector.TimeoutSeconds,
                dto.MaxRetries ?? connector.MaxRetries,
                dto.RetryBackoffStrategy ?? connector.RetryBackoffStrategy,
                dto.CircuitBreakerEnabled ?? connector.CircuitBreakerEnabled,
                updatedBy
            );
        }

        // Update compliance if provided
        if (!string.IsNullOrEmpty(dto.DataClassification))
        {
            connector.UpdateCompliance(
                dto.DataClassification,
                dto.AuditLoggingEnabled ?? connector.AuditLoggingEnabled,
                dto.TLSVersion ?? connector.TLSVersion,
                dto.ComplianceTags ?? connector.ComplianceTags,
                updatedBy
            );
        }

        // Update endpoints if provided
        if (dto.Endpoints != null)
        {
            // Clear existing endpoints and add new ones
            foreach (var existingEndpoint in connector.Endpoints.ToList())
            {
                connector.RemoveEndpoint(existingEndpoint.Path, existingEndpoint.Method, updatedBy);
            }

            foreach (var endpointDto in dto.Endpoints)
            {
                var endpoint = _mapper.Map<APIEndpoint>(endpointDto);
                connector.AddEndpoint(endpoint, updatedBy);
            }
        }

        // Update custom parameters if provided
        if (dto.CustomParameters != null)
        {
            // Clear existing parameters and add new ones
            connector.ClearCustomParameters();
            
            foreach (var paramDto in dto.CustomParameters)
            {
                var parameter = CustomParameter.Create(
                    connector.Id,
                    paramDto.Name,
                    paramDto.Value,
                    paramDto.Location,
                    paramDto.Required,
                    paramDto.Description,
                    updatedBy
                );
                connector.AddCustomParameter(parameter);
            }
        }

        // Recalculate completeness percentage after update
        connector.CalculateAndUpdateCompleteness(updatedBy);

        await _unitOfWork.UILConnectors.UpdateAsync(connector);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UILConnectorDto>(connector);
    }

    public async Task DeleteAsync(int id, string deletedBy)
    {
        var connector = await _unitOfWork.UILConnectors.GetByIdAsync(id);
        if (connector == null)
            throw new KeyNotFoundException($"UIL Connector with ID {id} not found");

        connector.MarkAsDeleted(deletedBy);
        await _unitOfWork.UILConnectors.UpdateAsync(connector);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<UILConnectorDto> ActivateAsync(int id, string updatedBy)
    {
        var connector = await _unitOfWork.UILConnectors.GetByIdAsync(id);
        if (connector == null)
            throw new KeyNotFoundException($"UIL Connector with ID {id} not found");

        connector.MarkAsActive(updatedBy);
        await _unitOfWork.UILConnectors.UpdateAsync(connector);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UILConnectorDto>(connector);
    }

    public async Task<UILConnectorDto> DeactivateAsync(int id, string updatedBy)
    {
        var connector = await _unitOfWork.UILConnectors.GetByIdAsync(id);
        if (connector == null)
            throw new KeyNotFoundException($"UIL Connector with ID {id} not found");

        connector.MarkAsInactive(updatedBy);
        await _unitOfWork.UILConnectors.UpdateAsync(connector);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UILConnectorDto>(connector);
    }

    public async Task<TestConnectionResultDto> TestConnectionAsync(int id, TestConnectionDto? testDto = null)
    {
        var connector = await _unitOfWork.UILConnectors.GetByIdAsync(id);
        if (connector == null)
            throw new KeyNotFoundException($"UIL Connector with ID {id} not found");

        var result = new TestConnectionResultDto();
        var startTime = DateTime.UtcNow;

        try
        {
            // Build test URL
            var testUrl = connector.BaseUrl;
            if (testDto?.TestEndpoint != null)
            {
                testUrl = $"{connector.BaseUrl.TrimEnd('/')}/{testDto.TestEndpoint.TrimStart('/')}";
            }

            // Create request
            var request = new HttpRequestMessage
            {
                RequestUri = new Uri(testUrl),
                Method = new HttpMethod(testDto?.TestMethod ?? "GET")
            };

            // Add content if provided
            if (!string.IsNullOrEmpty(testDto?.TestPayload))
            {
                request.Content = new StringContent(testDto.TestPayload, System.Text.Encoding.UTF8, "application/json");
            }

            // Add authentication headers based on connector.AuthType
            if (!string.IsNullOrEmpty(connector.EncryptedCredentials))
            {
                switch (connector.AuthType.ToUpper())
                {
                    case "BEARER":
                        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", connector.EncryptedCredentials);
                        break;
                    case "BASIC":
                        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", connector.EncryptedCredentials);
                        break;
                    case "APIKEY":
                        // Assume API key goes in header as "X-API-Key"
                        request.Headers.Add("X-API-Key", connector.EncryptedCredentials);
                        break;
                }
            }

            // Set timeout
            _httpClient.Timeout = TimeSpan.FromSeconds(connector.TimeoutSeconds);

            // Send request
            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            var endTime = DateTime.UtcNow;

            result.Success = response.IsSuccessStatusCode;
            result.StatusCode = (int)response.StatusCode;
            result.Response = responseContent;
            result.ResponseTimeMs = (int)(endTime - startTime).TotalMilliseconds;

            // Record test result
            connector.RecordTestResult(
                result.Success,
                testDto?.TestPayload,
                responseContent,
                result.Success ? null : $"HTTP {result.StatusCode}",
                "System"
            );
        }
        catch (Exception ex)
        {
            var endTime = DateTime.UtcNow;
            result.Success = false;
            result.ErrorMessage = ex.Message;
            result.ResponseTimeMs = (int)(endTime - startTime).TotalMilliseconds;

            // Record test failure
            connector.RecordTestResult(
                false,
                testDto?.TestPayload,
                null,
                ex.Message,
                "System"
            );
        }

        await _unitOfWork.UILConnectors.UpdateAsync(connector);
        await _unitOfWork.SaveChangesAsync();

        return result;
    }

    public async Task<UILConnectorDto> UpdateCompletenessAsync(
        int id,
        int percentage,
        List<string> missingFields,
        List<string> suggestions,
        string updatedBy)
    {
        var connector = await _unitOfWork.UILConnectors.GetByIdAsync(id);
        if (connector == null)
            throw new KeyNotFoundException($"UIL Connector with ID {id} not found");

        connector.UpdateCompleteness(percentage, missingFields, suggestions, updatedBy);
        await _unitOfWork.UILConnectors.UpdateAsync(connector);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UILConnectorDto>(connector);
    }
}
