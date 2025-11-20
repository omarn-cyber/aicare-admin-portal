# Code Generation Guide - Application Layer

This document provides templates and specifications for generating all DTOs, validators, mappers, and services for the AI-Care Platform Core.

## Overview

**Total Files to Generate:**
- 48 DTO files (16 entities × 3 DTOs each)
- 32 Validator files (16 entities × 2 validators each)
- 16 AutoMapper profiles
- 16 Service interfaces
- 16 Service implementations
- **Total: ~128 files**

---

## DTO Templates

### Template 1: Response DTO (EntityDto.cs)

```csharp
namespace AICare.Application.DTOs.{EntityPlural};

/// <summary>
/// Response DTO for {Entity}
/// </summary>
public class {Entity}Dto
{
    public Guid {Entity}Id { get; set; }
    public Guid? FacilityId { get; set; }  // If tenant-scoped
    
    // Entity-specific properties
    public string Name { get; set; } = string.Empty;
    // ... other properties
    
    public bool IsActive { get; set; }  // If AuditableEntity
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties (as nested DTOs)
    public FacilityDto? Facility { get; set; }
}
```

### Template 2: Create DTO (CreateEntityDto.cs)

```csharp
namespace AICare.Application.DTOs.{EntityPlural};

/// <summary>
/// DTO for creating a new {Entity}
/// </summary>
public class Create{Entity}Dto
{
    public Guid? FacilityId { get; set; }  // If tenant-scoped
    
    // Required fields for creation
    public string Name { get; set; } = string.Empty;
    // ... other required properties
}
```

### Template 3: Update DTO (UpdateEntityDto.cs)

```csharp
namespace AICare.Application.DTOs.{EntityPlural};

/// <summary>
/// DTO for updating an existing {Entity}
/// </summary>
public class Update{Entity}Dto
{
    public Guid {Entity}Id { get; set; }
    
    // Updatable fields (all optional)
    public string? Name { get; set; }
    public bool? IsActive { get; set; }  // If AuditableEntity
    // ... other updatable properties
}
```

---

## Validator Templates

### Template 1: Create Validator

```csharp
namespace AICare.Application.Validators.{EntityPlural};

using FluentValidation;
using AICare.Application.DTOs.{EntityPlural};

public class Create{Entity}DtoValidator : AbstractValidator<Create{Entity}Dto>
{
    public Create{Entity}DtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("{PropertyName} is required")
            .MaximumLength(200).WithMessage("{PropertyName} must not exceed 200 characters");
        
        RuleFor(x => x.FacilityId)
            .NotEmpty().WithMessage("{PropertyName} is required");
        
        // ... other validation rules
    }
}
```

### Template 2: Update Validator

```csharp
namespace AICare.Application.Validators.{EntityPlural};

using FluentValidation;
using AICare.Application.DTOs.{EntityPlural};

public class Update{Entity}DtoValidator : AbstractValidator<Update{Entity}Dto>
{
    public Update{Entity}DtoValidator()
    {
        RuleFor(x => x.{Entity}Id)
            .NotEmpty().WithMessage("{PropertyName} is required");
        
        RuleFor(x => x.Name)
            .MaximumLength(200).WithMessage("{PropertyName} must not exceed 200 characters")
            .When(x => x.Name != null);
        
        // ... other validation rules
    }
}
```

---

## AutoMapper Profile Template

```csharp
namespace AICare.Application.Mappings;

using AutoMapper;
using AICare.Domain.Entities;
using AICare.Application.DTOs.{EntityPlural};

public class {Entity}MappingProfile : Profile
{
    public {Entity}MappingProfile()
    {
        // Entity -> DTO
        CreateMap<{Entity}, {Entity}Dto>()
            .ForMember(dest => dest.{Entity}Id, opt => opt.MapFrom(src => src.{Entity}Id));
        
        // CreateDTO -> Entity
        CreateMap<Create{Entity}Dto, {Entity}>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.{Entity}Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
        
        // UpdateDTO -> Entity (partial update)
        CreateMap<Update{Entity}Dto, {Entity}>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
```

---

## Service Interface Template

```csharp
namespace AICare.Application.Interfaces;

using AICare.Application.DTOs.{EntityPlural};
using AICare.Application.DTOs.Common;

public interface I{Entity}Service
{
    Task<PaginatedResponse<{Entity}Dto>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<{Entity}Dto?> GetByIdAsync(Guid {entity}Id, CancellationToken cancellationToken = default);
    Task<{Entity}Dto> CreateAsync(Create{Entity}Dto dto, CancellationToken cancellationToken = default);
    Task<{Entity}Dto> UpdateAsync(Update{Entity}Dto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid {entity}Id, CancellationToken cancellationToken = default);
    Task<IEnumerable<{Entity}Dto>> SearchAsync(string query, CancellationToken cancellationToken = default);
}
```

---

## Service Implementation Template

```csharp
namespace AICare.Application.Services;

using AutoMapper;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Application.Interfaces;
using AICare.Application.DTOs.{EntityPlural};
using AICare.Application.DTOs.Common;

public class {Entity}Service : I{Entity}Service
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public {Entity}Service(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PaginatedResponse<{Entity}Dto>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var entities = await _unitOfWork.{EntityPlural}.GetAllAsync(cancellationToken);
        var dtos = _mapper.Map<IEnumerable<{Entity}Dto>>(entities);
        
        var totalCount = await _unitOfWork.{EntityPlural}.CountAsync(cancellationToken: cancellationToken);
        var pagedDtos = dtos.Skip((page - 1) * pageSize).Take(pageSize);
        
        return new PaginatedResponse<{Entity}Dto>
        {
            Data = pagedDtos,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<{Entity}Dto?> GetByIdAsync(Guid {entity}Id, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.{EntityPlural}.GetByExternalIdAsync({entity}Id, cancellationToken);
        return entity == null ? null : _mapper.Map<{Entity}Dto>(entity);
    }

    public async Task<{Entity}Dto> CreateAsync(Create{Entity}Dto dto, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<{Entity}>(dto);
        entity.{Entity}Id = Guid.NewGuid();
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        
        await _unitOfWork.{EntityPlural}.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return _mapper.Map<{Entity}Dto>(entity);
    }

    public async Task<{Entity}Dto> UpdateAsync(Update{Entity}Dto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.{EntityPlural}.GetByExternalIdAsync(dto.{Entity}Id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"{Entity} with ID {dto.{Entity}Id} not found");
        
        _mapper.Map(dto, entity);
        entity.UpdatedAt = DateTime.UtcNow;
        
        await _unitOfWork.{EntityPlural}.UpdateAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return _mapper.Map<{Entity}Dto>(entity);
    }

    public async Task DeleteAsync(Guid {entity}Id, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.{EntityPlural}.GetByExternalIdAsync({entity}Id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"{Entity} with ID {entity}Id not found");
        
        await _unitOfWork.{EntityPlural}.DeleteAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<{Entity}Dto>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var entities = await _unitOfWork.{EntityPlural}.FindAsync(
            x => x.Name.Contains(query),
            cancellationToken);
        return _mapper.Map<IEnumerable<{Entity}Dto>>(entities);
    }
}
```

---

## Entity-Specific Configurations

### 1. User
- **Special Fields**: `PasswordHash` (exclude from DTOs), `LastLoginAt`
- **Validation**: Email format, password strength, unique username/email
- **Relationships**: Facility, Roles (many-to-many)

### 2. Facility
- **Special Fields**: None
- **Validation**: Unique name, email format, phone format
- **Relationships**: Users, Workflows, ApiDefinitions, etc.

### 3. Role
- **Special Fields**: `Permissions` (JSON array), `IsSystem` (prevent deletion)
- **Validation**: Unique name, valid permission strings
- **Relationships**: Users (many-to-many)

### 4. ApiDefinition
- **Special Fields**: `RequestSchema`, `ResponseSchema` (JSON), `PathTemplate`
- **Validation**: Valid URL, HTTP method enum, JSON schema validation
- **Relationships**: Facility (optional)

### 5. IntegrationProfile
- **Special Fields**: `Headers` (JSON), `RetryPolicy` (JSON), `TimeoutMs`
- **Validation**: Valid endpoint URL, timeout > 0, valid JSON
- **Relationships**: Facility (optional), FieldMappings

### 6. FieldMapping
- **Special Fields**: `Transformation` (expression string)
- **Validation**: Valid source/target field names
- **Relationships**: IntegrationProfile

### 7. Prompt
- **Special Fields**: `Template` (with variables), `Variables` (JSON), `Version`
- **Validation**: Valid template syntax, language code (ISO 639-1)
- **Relationships**: Facility (optional)

### 8. Tool
- **Special Fields**: `Config` (JSON)
- **Validation**: Valid tool type, valid JSON config
- **Relationships**: Facility (optional)

### 9. Workflow
- **Special Fields**: `Definition` (JSON workflow graph)
- **Validation**: Valid JSON workflow definition
- **Relationships**: Facility (optional), WorkflowAssignments

### 10. WorkflowAssignment
- **Special Fields**: `AssignedAt`, `AssignedBy`
- **Validation**: Either UserId or FacilityId must be provided
- **Relationships**: Workflow, User (optional), Facility (optional)

### 11. AuditLog
- **Special Fields**: `OldValue`, `NewValue` (JSON), `CorrelationId`
- **Validation**: Read-only (no create/update DTOs)
- **Relationships**: User (optional), Facility (optional)

### 12. IntegrationLog
- **Special Fields**: `Request`, `Response` (JSON), `Duration`, `StatusCode`
- **Validation**: Read-only (no create/update DTOs)
- **Relationships**: IntegrationProfile (optional), User (optional), Facility (optional)

### 13. AIProvider
- **Special Fields**: `ApiKeyEncrypted` (exclude from DTOs), `Temperature`, `MaxTokens`
- **Validation**: Valid provider name, temperature 0.0-1.0, maxTokens > 0
- **Relationships**: Facility (optional)

### 14. AIQuota
- **Special Fields**: `MaxTokens`, `UsedTokens`, `ResetAt`
- **Validation**: MaxTokens > 0, UsedTokens >= 0
- **Relationships**: Facility (optional), User (optional)

### 15. TokenUsageLog
- **Special Fields**: `PromptTokens`, `CompletionTokens`, `TotalTokens`, `Cost`
- **Validation**: Read-only (no create/update DTOs)
- **Relationships**: User, Facility, AIProvider

### 16. UserRoleAssignment
- **Special Fields**: `AssignedAt`, `AssignedBy`
- **Validation**: Valid UserId and RoleId
- **Relationships**: User, Role

---

## Common DTOs

### PaginatedResponse.cs

```csharp
namespace AICare.Application.DTOs.Common;

public class PaginatedResponse<T>
{
    public IEnumerable<T> Data { get; set; } = new List<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}
```

### ApiResponse.cs

```csharp
namespace AICare.Application.DTOs.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
}
```

---

## Generation Instructions

1. **For each entity**, create 3 DTO files using templates above
2. **For each entity** (except read-only logs), create 2 validator files
3. **For each entity**, create 1 AutoMapper profile
4. **For each entity**, create 1 service interface and 1 service implementation
5. Replace placeholders: `{Entity}`, `{EntityPlural}`, `{entity}`
6. Add entity-specific properties and validation rules
7. Test compilation after generating each batch

---

*This guide enables systematic generation of all Application layer code.*
