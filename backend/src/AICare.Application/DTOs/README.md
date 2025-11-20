# DTOs (Data Transfer Objects)

This directory contains all DTOs for the AI-Care Platform Core API.

## DTO Pattern

Each entity has three types of DTOs:

### 1. **Response DTO** (`EntityDto`)
Used for API responses. Contains all fields exposed to clients.
- Uses GUID identifiers (never exposes internal `Id`)
- Includes navigation properties as nested DTOs
- Read-only, immutable

### 2. **Create DTO** (`CreateEntityDto`)
Used for creating new entities via API.
- Excludes system-generated fields (IDs, timestamps)
- Includes all required fields for creation
- Validated with FluentValidation

### 3. **Update DTO** (`UpdateEntityDto`)
Used for updating existing entities via API.
- Includes GUID identifier
- Contains only updatable fields
- Validated with FluentValidation

## Example: User DTOs

```csharp
// Response DTO
public class UserDto
{
    public Guid UserId { get; set; }
    public Guid FacilityId { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public FacilityDto? Facility { get; set; }
    public List<RoleDto> Roles { get; set; }
}

// Create DTO
public class CreateUserDto
{
    public Guid FacilityId { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }
}

// Update DTO
public class UpdateUserDto
{
    public Guid UserId { get; set; }
    public string? Email { get; set; }
    public string? FullName { get; set; }
    public bool? IsActive { get; set; }
}
```

## Directory Structure

```
DTOs/
├── Common/
│   ├── PaginatedResponse.cs
│   └── ApiResponse.cs
├── Users/
│   ├── UserDto.cs
│   ├── CreateUserDto.cs
│   └── UpdateUserDto.cs
├── Facilities/
│   ├── FacilityDto.cs
│   ├── CreateFacilityDto.cs
│   └── UpdateFacilityDto.cs
├── Roles/
├── ApiDefinitions/
├── IntegrationProfiles/
├── Prompts/
├── Tools/
├── Workflows/
├── AuditLogs/
└── AIProviders/
```

## AutoMapper Mapping

DTOs are mapped to/from entities using AutoMapper profiles in the `Mappings/` directory.

## Validation

All Create and Update DTOs have corresponding FluentValidation validators in the `Validators/` directory.

---

*Part of AI-Care Platform Core v1.0 - Clean Architecture Implementation*
