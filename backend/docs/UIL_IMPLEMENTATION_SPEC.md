# UIL (Universal Integration Layer) Implementation Specification

## Overview

The UIL serves as the API Gateway and integration hub for the AI-Care Platform Core, providing routing, authentication, rate limiting, logging, and tenant-level configuration.

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    UIL (API Gateway)                        │
├─────────────────────────────────────────────────────────────┤
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐     │
│  │ Authentication│  │ Rate Limiting│  │   Logging    │     │
│  │  Middleware   │  │  Middleware  │  │  Middleware  │     │
│  └──────────────┘  └──────────────┘  └──────────────┘     │
├─────────────────────────────────────────────────────────────┤
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐     │
│  │ API Catalog  │  │   Routing    │  │ Transformation│     │
│  │   Service    │  │   Engine     │  │    Engine     │     │
│  └──────────────┘  └──────────────┘  └──────────────┘     │
├─────────────────────────────────────────────────────────────┤
│                  Backend Services                           │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐     │
│  │  Admin API   │  │   Auth API   │  │ Workflow API │     │
│  └──────────────┘  └──────────────┘  └──────────────┘     │
└─────────────────────────────────────────────────────────────┘
```

## Project Structure

```
AICare.UIL/
├── Middleware/
│   ├── AuthenticationMiddleware.cs
│   ├── RateLimitingMiddleware.cs
│   ├── LoggingMiddleware.cs
│   ├── TenantResolutionMiddleware.cs
│   └── ExceptionHandlingMiddleware.cs
├── Services/
│   ├── ApiCatalogService.cs
│   ├── RoutingService.cs
│   ├── TransformationService.cs
│   └── IntegrationExecutor.cs
├── Models/
│   ├── IntegrationRequest.cs
│   ├── IntegrationResponse.cs
│   └── RoutingContext.cs
├── Configuration/
│   ├── UILOptions.cs
│   └── RateLimitOptions.cs
└── DependencyInjection.cs
```

## 1. Authentication Middleware

**File**: `Middleware/AuthenticationMiddleware.cs`

```csharp
using System.IdentityModel.Tokens.Json;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AICare.UIL.Middleware;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly UILOptions _options;

    public AuthenticationMiddleware(RequestDelegate next, IOptions<UILOptions> options)
    {
        _next = next;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authentication for public endpoints
        if (IsPublicEndpoint(context.Request.Path))
        {
            await _next(context);
            return;
        }

        var token = ExtractToken(context.Request);
        if (string.IsNullOrEmpty(token))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Missing authentication token" });
            return;
        }

        try
        {
            var principal = ValidateToken(token);
            context.User = principal;
            
            // Extract tenant context
            var facilityId = principal.FindFirst("FacilityId")?.Value;
            if (!string.IsNullOrEmpty(facilityId))
            {
                context.Items["FacilityId"] = Guid.Parse(facilityId);
            }

            await _next(context);
        }
        catch (Exception)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid authentication token" });
        }
    }

    private string? ExtractToken(HttpRequest request)
    {
        var authHeader = request.Headers["Authorization"].FirstOrDefault();
        if (authHeader?.StartsWith("Bearer ") == true)
        {
            return authHeader.Substring("Bearer ".Length).Trim();
        }
        return null;
    }

    private ClaimsPrincipal ValidateToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_options.JwtSecret);

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = _options.JwtIssuer,
            ValidateAudience = true,
            ValidAudience = _options.JwtAudience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        return tokenHandler.ValidateToken(token, validationParameters, out _);
    }

    private bool IsPublicEndpoint(PathString path)
    {
        var publicPaths = new[] { "/api/auth/login", "/api/auth/register", "/health" };
        return publicPaths.Any(p => path.StartsWithSegments(p));
    }
}
```

## 2. Rate Limiting Middleware

**File**: `Middleware/RateLimitingMiddleware.cs`

```csharp
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace AICare.UIL.Middleware;

public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly RateLimitOptions _options;
    private static readonly ConcurrentDictionary<string, RateLimitInfo> _rateLimits = new();

    public RateLimitingMiddleware(RequestDelegate next, IOptions<RateLimitOptions> options)
    {
        _next = next;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientId = GetClientIdentifier(context);
        var rateLimitInfo = _rateLimits.GetOrAdd(clientId, _ => new RateLimitInfo());

        lock (rateLimitInfo)
        {
            // Clean up old requests
            rateLimitInfo.Requests.RemoveAll(r => r < DateTime.UtcNow.AddMinutes(-1));

            // Check rate limit
            if (rateLimitInfo.Requests.Count >= _options.RequestsPerMinute)
            {
                context.Response.StatusCode = 429;
                context.Response.Headers["Retry-After"] = "60";
                await context.Response.WriteAsJsonAsync(new 
                { 
                    error = "Rate limit exceeded",
                    limit = _options.RequestsPerMinute,
                    retryAfter = 60
                });
                return;
            }

            rateLimitInfo.Requests.Add(DateTime.UtcNow);
        }

        await _next(context);
    }

    private string GetClientIdentifier(HttpContext context)
    {
        // Use user ID if authenticated, otherwise IP address
        var userId = context.User?.FindFirst("UserId")?.Value;
        if (!string.IsNullOrEmpty(userId))
        {
            return $"user:{userId}";
        }

        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return $"ip:{ipAddress}";
    }

    private class RateLimitInfo
    {
        public List<DateTime> Requests { get; set; } = new();
    }
}
```

## 3. Logging Middleware

**File**: `Middleware/LoggingMiddleware.cs`

```csharp
using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace AICare.UIL.Middleware;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = Guid.NewGuid();
        context.Items["CorrelationId"] = correlationId;
        context.Response.Headers["X-Correlation-ID"] = correlationId.ToString();

        var stopwatch = Stopwatch.StartNew();
        var originalBodyStream = context.Response.Body;

        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await LogRequest(context, correlationId);
            await _next(context);
            stopwatch.Stop();
            await LogResponse(context, correlationId, stopwatch.ElapsedMilliseconds);
        }
        finally
        {
            await responseBody.CopyToAsync(originalBodyStream);
            context.Response.Body = originalBodyStream;
        }
    }

    private async Task LogRequest(HttpContext context, Guid correlationId)
    {
        var request = context.Request;
        var userId = context.User?.FindFirst("UserId")?.Value;
        var facilityId = context.Items["FacilityId"]?.ToString();

        _logger.LogInformation(
            "UIL Request: {Method} {Path} | CorrelationId: {CorrelationId} | UserId: {UserId} | FacilityId: {FacilityId}",
            request.Method,
            request.Path,
            correlationId,
            userId ?? "anonymous",
            facilityId ?? "none"
        );
    }

    private async Task LogResponse(HttpContext context, Guid correlationId, long durationMs)
    {
        _logger.LogInformation(
            "UIL Response: {StatusCode} | CorrelationId: {CorrelationId} | Duration: {Duration}ms",
            context.Response.StatusCode,
            correlationId,
            durationMs
        );
    }
}
```

## 4. API Catalog Service

**File**: `Services/ApiCatalogService.cs`

```csharp
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;

namespace AICare.UIL.Services;

public class ApiCatalogService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ApiCatalogService> _logger;

    public ApiCatalogService(IUnitOfWork unitOfWork, ILogger<ApiCatalogService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiDefinition?> FindApiDefinitionAsync(string method, string path, Guid? facilityId)
    {
        // Try facility-specific definition first
        if (facilityId.HasValue)
        {
            var facilityApi = await _unitOfWork.ApiDefinitions.FirstOrDefaultAsync(
                a => a.Method == method && 
                     a.PathTemplate == path && 
                     a.FacilityId == facilityId.Value &&
                     a.IsActive);

            if (facilityApi != null)
                return facilityApi;
        }

        // Fall back to global definition
        return await _unitOfWork.ApiDefinitions.FirstOrDefaultAsync(
            a => a.Method == method && 
                 a.PathTemplate == path && 
                 a.FacilityId == null &&
                 a.IsActive);
    }

    public async Task<IntegrationProfile?> FindIntegrationProfileAsync(string actionType, string dataType, Guid? facilityId)
    {
        // Try facility-specific profile first
        if (facilityId.HasValue)
        {
            var facilityProfile = await _unitOfWork.IntegrationProfiles.FirstOrDefaultAsync(
                p => p.ActionType == actionType && 
                     p.DataType == dataType && 
                     p.FacilityId == facilityId.Value &&
                     p.IsActive);

            if (facilityProfile != null)
                return facilityProfile;
        }

        // Fall back to global profile
        return await _unitOfWork.IntegrationProfiles.FirstOrDefaultAsync(
            p => p.ActionType == actionType && 
                 p.DataType == dataType && 
                 p.FacilityId == null &&
                 p.IsActive);
    }
}
```

## 5. Routing Service

**File**: `Services/RoutingService.cs`

```csharp
using System.Text.RegularExpressions;
using AICare.Domain.Entities;

namespace AICare.UIL.Services;

public class RoutingService
{
    public string BuildTargetUrl(ApiDefinition apiDef, Dictionary<string, string> pathParams, Dictionary<string, string> queryParams)
    {
        var url = apiDef.BaseUrl.TrimEnd('/') + "/" + apiDef.PathTemplate.TrimStart('/');

        // Replace path parameters
        foreach (var param in pathParams)
        {
            url = url.Replace($"{{{param.Key}}}", param.Value);
        }

        // Add query parameters
        if (queryParams.Any())
        {
            var queryString = string.Join("&", queryParams.Select(kv => $"{kv.Key}={Uri.EscapeDataString(kv.Value)}"));
            url += "?" + queryString;
        }

        return url;
    }

    public Dictionary<string, string> ExtractPathParameters(string pathTemplate, string actualPath)
    {
        var parameters = new Dictionary<string, string>();
        var templateParts = pathTemplate.Split('/');
        var pathParts = actualPath.Split('/');

        if (templateParts.Length != pathParts.Length)
            return parameters;

        for (int i = 0; i < templateParts.Length; i++)
        {
            var templatePart = templateParts[i];
            if (templatePart.StartsWith("{") && templatePart.EndsWith("}"))
            {
                var paramName = templatePart.Trim('{', '}');
                parameters[paramName] = pathParts[i];
            }
        }

        return parameters;
    }
}
```

## 6. Transformation Service

**File**: `Services/TransformationService.cs`

```csharp
using System.Text.Json;
using AICare.Domain.Entities;

namespace AICare.UIL.Services;

public class TransformationService
{
    public async Task<object> TransformRequestAsync(object requestData, List<FieldMapping> mappings)
    {
        var json = JsonSerializer.Serialize(requestData);
        var document = JsonDocument.Parse(json);
        var transformed = new Dictionary<string, object?>();

        foreach (var mapping in mappings)
        {
            var sourceValue = GetValueFromPath(document.RootElement, mapping.SourceField);
            var transformedValue = ApplyTransformation(sourceValue, mapping.Transformation);
            
            if (transformedValue != null || mapping.Required)
            {
                SetValueAtPath(transformed, mapping.TargetField, transformedValue ?? mapping.DefaultValue);
            }
        }

        return transformed;
    }

    private object? GetValueFromPath(JsonElement element, string path)
    {
        var parts = path.Split('.');
        var current = element;

        foreach (var part in parts)
        {
            if (current.ValueKind == JsonValueKind.Object && current.TryGetProperty(part, out var property))
            {
                current = property;
            }
            else
            {
                return null;
            }
        }

        return current.ValueKind switch
        {
            JsonValueKind.String => current.GetString(),
            JsonValueKind.Number => current.GetDecimal(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => null
        };
    }

    private object? ApplyTransformation(object? value, string? transformation)
    {
        if (value == null || string.IsNullOrEmpty(transformation))
            return value;

        // Simple transformation examples
        return transformation.ToLower() switch
        {
            "uppercase" => value.ToString()?.ToUpper(),
            "lowercase" => value.ToString()?.ToLower(),
            "trim" => value.ToString()?.Trim(),
            _ => value
        };
    }

    private void SetValueAtPath(Dictionary<string, object?> target, string path, object? value)
    {
        var parts = path.Split('.');
        var current = target;

        for (int i = 0; i < parts.Length - 1; i++)
        {
            if (!current.ContainsKey(parts[i]))
            {
                current[parts[i]] = new Dictionary<string, object?>();
            }
            current = (Dictionary<string, object?>)current[parts[i]]!;
        }

        current[parts[^1]] = value;
    }
}
```

## 7. Integration Executor

**File**: `Services/IntegrationExecutor.cs`

```csharp
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using AICare.Domain.Entities;
using AICare.Domain.Interfaces;

namespace AICare.UIL.Services;

public class IntegrationExecutor
{
    private readonly HttpClient _httpClient;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TransformationService _transformationService;
    private readonly ILogger<IntegrationExecutor> _logger;

    public IntegrationExecutor(
        HttpClient httpClient,
        IUnitOfWork unitOfWork,
        TransformationService transformationService,
        ILogger<IntegrationExecutor> logger)
    {
        _httpClient = httpClient;
        _unitOfWork = unitOfWork;
        _transformationService = transformationService;
        _logger = logger;
    }

    public async Task<IntegrationResponse> ExecuteAsync(IntegrationProfile profile, object requestData, Guid correlationId, Guid? userId, Guid? facilityId)
    {
        var stopwatch = Stopwatch.StartNew();
        var integrationLog = new IntegrationLog
        {
            ProfileId = profile.ProfileId,
            CorrelationId = correlationId,
            ActionType = profile.ActionType,
            UserId = userId,
            FacilityId = facilityId
        };

        try
        {
            // Load field mappings
            var mappings = await _unitOfWork.FieldMappings.FindAsync(m => m.ProfileId == profile.ProfileId);
            
            // Transform request
            var transformedData = await _transformationService.TransformRequestAsync(requestData, mappings.ToList());
            var requestJson = JsonSerializer.Serialize(transformedData);
            integrationLog.Request = requestJson;

            // Build HTTP request
            var httpRequest = new HttpRequestMessage(new HttpMethod(profile.Method), profile.Endpoint);
            httpRequest.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");

            // Add headers
            if (!string.IsNullOrEmpty(profile.Headers))
            {
                var headers = JsonSerializer.Deserialize<Dictionary<string, string>>(profile.Headers);
                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        httpRequest.Headers.Add(header.Key, header.Value);
                    }
                }
            }

            // Execute request
            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(profile.TimeoutMs));
            var httpResponse = await _httpClient.SendAsync(httpRequest, cts.Token);
            var responseJson = await httpResponse.Content.ReadAsStringAsync();

            stopwatch.Stop();

            integrationLog.Response = responseJson;
            integrationLog.StatusCode = (int)httpResponse.StatusCode;
            integrationLog.Duration = (int)stopwatch.ElapsedMilliseconds;
            integrationLog.Success = httpResponse.IsSuccessStatusCode;

            await _unitOfWork.IntegrationLogs.AddAsync(integrationLog);
            await _unitOfWork.SaveChangesAsync();

            return new IntegrationResponse
            {
                Success = httpResponse.IsSuccessStatusCode,
                StatusCode = (int)httpResponse.StatusCode,
                Data = responseJson,
                Duration = (int)stopwatch.ElapsedMilliseconds
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            
            integrationLog.Success = false;
            integrationLog.ErrorMessage = ex.Message;
            integrationLog.Duration = (int)stopwatch.ElapsedMilliseconds;

            await _unitOfWork.IntegrationLogs.AddAsync(integrationLog);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogError(ex, "Integration execution failed: {ActionType}", profile.ActionType);

            return new IntegrationResponse
            {
                Success = false,
                ErrorMessage = ex.Message,
                Duration = (int)stopwatch.ElapsedMilliseconds
            };
        }
    }
}

public class IntegrationResponse
{
    public bool Success { get; set; }
    public int? StatusCode { get; set; }
    public string? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public int Duration { get; set; }
}
```

## 8. Configuration

**File**: `Configuration/UILOptions.cs`

```csharp
namespace AICare.UIL.Configuration;

public class UILOptions
{
    public string JwtSecret { get; set; } = string.Empty;
    public string JwtIssuer { get; set; } = "AICare.Platform";
    public string JwtAudience { get; set; } = "AICare.API";
    public int JwtExpirationMinutes { get; set; } = 60;
}

public class RateLimitOptions
{
    public int RequestsPerMinute { get; set; } = 60;
    public bool Enabled { get; set; } = true;
}
```

## 9. Dependency Injection

**File**: `DependencyInjection.cs`

```csharp
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AICare.UIL.Configuration;
using AICare.UIL.Services;

namespace AICare.UIL;

public static class DependencyInjection
{
    public static IServiceCollection AddUIL(this IServiceCollection services, IConfiguration configuration)
    {
        // Configuration
        services.Configure<UILOptions>(configuration.GetSection("UIL"));
        services.Configure<RateLimitOptions>(configuration.GetSection("RateLimit"));

        // Services
        services.AddScoped<ApiCatalogService>();
        services.AddScoped<RoutingService>();
        services.AddScoped<TransformationService>();
        services.AddScoped<IntegrationExecutor>();

        // HTTP Client
        services.AddHttpClient<IntegrationExecutor>();

        return services;
    }
}
```

## 10. Project File

**File**: `AICare.UIL.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\AICare.Domain\AICare.Domain.csproj" />
    <ProjectReference Include="..\AICare.Application\AICare.Application.csproj" />
    <ProjectReference Include="..\AICare.Infrastructure\AICare.Infrastructure.csproj" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
    <PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="7.0.0" />
  </ItemGroup>

</Project>
```

---

## Usage in API Project

In `AICare.API/Program.cs`:

```csharp
var builder = WebApplication.CreateBuilder(args);

// Add UIL
builder.Services.AddUIL(builder.Configuration);

var app = builder.Build();

// Use UIL middleware
app.UseMiddleware<LoggingMiddleware>();
app.UseMiddleware<AuthenticationMiddleware>();
app.UseMiddleware<RateLimitingMiddleware>();

app.Run();
```

---

*Part of AI-Care Platform Core v1.0 - UIL Implementation*
