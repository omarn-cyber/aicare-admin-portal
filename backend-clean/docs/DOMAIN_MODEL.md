# AI-Care Platform Core - Domain Model Design

**Version:** 2.0  
**Date:** November 20, 2025  
**Status:** Clean Architecture Implementation

---

## Domain-Driven Design Principles

### Bounded Contexts

The AI-Care Platform Core is organized into the following bounded contexts:

1. **Tenant Management** - Multi-tenant organization and access control
2. **Integration Layer (UIL)** - External API catalog and integration management
3. **AI Configuration (ACE)** - LLM provider configuration and governance
4. **Workflow Management** - Reusable AI workflow templates and execution
5. **Audit & Compliance** - Immutable audit trail and compliance reporting

---

## Base Entity Hierarchy

### 1. BaseEntity (Abstract)
All entities inherit from this base class.

```csharp
public abstract class BaseEntity
{
    public int Id { get; protected set; }                    // Internal PK (auto-increment)
    public Guid ExternalId { get; protected set; }           // Public-facing GUID
    public DateTime CreatedAt { get; protected set; }
    public DateTime? UpdatedAt { get; protected set; }
    public string CreatedBy { get; protected set; }
    public string? UpdatedBy { get; protected set; }
    public bool IsDeleted { get; protected set; }            // Soft delete flag
    
    protected BaseEntity()
    {
        ExternalId = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        IsDeleted = false;
    }
    
    public void MarkAsDeleted(string deletedBy)
    {
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = deletedBy;
    }
}
```

### 2. TenantEntity (Abstract)
All tenant-scoped entities inherit from this.

```csharp
public abstract class TenantEntity : BaseEntity
{
    public Guid FacilityId { get; protected set; }
    public virtual Facility Facility { get; protected set; }
    
    protected TenantEntity() : base() { }
    
    protected TenantEntity(Guid facilityId) : base()
    {
        FacilityId = facilityId;
    }
}
```

### 3. LogEntity (Abstract)
High-volume log entities use long IDs.

```csharp
public abstract class LogEntity
{
    public long Id { get; protected set; }                   // Long PK for high volume
    public Guid ExternalId { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    
    protected LogEntity()
    {
        ExternalId = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }
}
```

---

## Domain Entities

### Tenant Management Context

#### Facility (Tenant)
Represents a tenant organization (hospital, clinic, etc.)

```csharp
public class Facility : BaseEntity
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string? Address { get; private set; }
    public string? ContactEmail { get; private set; }
    public string? ContactPhone { get; private set; }
    public bool IsActive { get; private set; }
    public FacilityType Type { get; private set; }
    public string? Settings { get; private set; }            // JSON configuration
    
    // Navigation properties
    public virtual ICollection<User> Users { get; private set; }
    public virtual ICollection<UserRoleAssignment> RoleAssignments { get; private set; }
    
    private Facility() : base() 
    {
        Users = new HashSet<User>();
        RoleAssignments = new HashSet<UserRoleAssignment>();
    }
    
    public static Facility Create(
        string name, 
        FacilityType type, 
        string createdBy,
        string? description = null,
        string? address = null,
        string? contactEmail = null,
        string? contactPhone = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Facility name is required", nameof(name));
            
        if (!string.IsNullOrEmpty(contactEmail) && !IsValidEmail(contactEmail))
            throw new ArgumentException("Invalid email format", nameof(contactEmail));
        
        return new Facility
        {
            Name = name,
            Type = type,
            Description = description,
            Address = address,
            ContactEmail = contactEmail,
            ContactPhone = contactPhone,
            IsActive = true,
            CreatedBy = createdBy
        };
    }
    
    public void Update(
        string? name = null,
        string? description = null,
        string? address = null,
        string? contactEmail = null,
        string? contactPhone = null,
        string updatedBy = null)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name;
        if (description != null) Description = description;
        if (address != null) Address = address;
        if (contactEmail != null) ContactEmail = contactEmail;
        if (contactPhone != null) ContactPhone = contactPhone;
        
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }
    
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
    
    private static bool IsValidEmail(string email) 
        => System.Text.RegularExpressions.Regex.IsMatch(email, 
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
}

public enum FacilityType
{
    Hospital,
    Clinic,
    Laboratory,
    Pharmacy,
    ResearchCenter,
    Other
}
```

#### User
Platform users with multi-facility access.

```csharp
public class User : BaseEntity
{
    public string Username { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public string? PhoneNumber { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public string? PreferredLanguage { get; private set; }
    public string? TimeZone { get; private set; }
    
    // Navigation properties
    public virtual ICollection<UserRoleAssignment> RoleAssignments { get; private set; }
    
    private User() : base()
    {
        RoleAssignments = new HashSet<UserRoleAssignment>();
    }
    
    public static User Create(
        string username,
        string email,
        string passwordHash,
        string createdBy,
        string? firstName = null,
        string? lastName = null)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required", nameof(username));
            
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required", nameof(email));
            
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required", nameof(passwordHash));
        
        return new User
        {
            Username = username,
            Email = email,
            PasswordHash = passwordHash,
            FirstName = firstName,
            LastName = lastName,
            IsActive = true,
            CreatedBy = createdBy
        };
    }
    
    public void UpdateProfile(
        string? email = null,
        string? firstName = null,
        string? lastName = null,
        string? phoneNumber = null,
        string? preferredLanguage = null,
        string? timeZone = null,
        string updatedBy = null)
    {
        if (!string.IsNullOrWhiteSpace(email)) Email = email;
        if (firstName != null) FirstName = firstName;
        if (lastName != null) LastName = lastName;
        if (phoneNumber != null) PhoneNumber = phoneNumber;
        if (preferredLanguage != null) PreferredLanguage = preferredLanguage;
        if (timeZone != null) TimeZone = timeZone;
        
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }
    
    public void ChangePassword(string newPasswordHash, string updatedBy)
    {
        PasswordHash = newPasswordHash;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }
    
    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }
    
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
    
    public string FullName => $"{FirstName} {LastName}".Trim();
}
```

#### Role
Defines permissions and access levels.

```csharp
public class Role : BaseEntity
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string Permissions { get; private set; }          // JSON array of permissions
    public RoleLevel Level { get; private set; }
    
    // Navigation properties
    public virtual ICollection<UserRoleAssignment> UserAssignments { get; private set; }
    
    private Role() : base()
    {
        UserAssignments = new HashSet<UserRoleAssignment>();
    }
    
    public static Role Create(
        string name,
        RoleLevel level,
        string[] permissions,
        string createdBy,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name is required", nameof(name));
            
        if (permissions == null || permissions.Length == 0)
            throw new ArgumentException("At least one permission is required", nameof(permissions));
        
        return new Role
        {
            Name = name,
            Level = level,
            Description = description,
            Permissions = System.Text.Json.JsonSerializer.Serialize(permissions),
            CreatedBy = createdBy
        };
    }
    
    public void UpdatePermissions(string[] permissions, string updatedBy)
    {
        if (permissions == null || permissions.Length == 0)
            throw new ArgumentException("At least one permission is required", nameof(permissions));
            
        Permissions = System.Text.Json.JsonSerializer.Serialize(permissions);
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }
    
    public string[] GetPermissions() 
        => System.Text.Json.JsonSerializer.Deserialize<string[]>(Permissions) ?? Array.Empty<string>();
}

public enum RoleLevel
{
    SuperAdmin = 0,      // Platform-wide access
    FacilityAdmin = 10,  // Full facility access
    Manager = 20,        // Department/team access
    User = 30,           // Standard user access
    ReadOnly = 40        // View-only access
}
```

#### UserRoleAssignment
Maps users to roles within facilities.

```csharp
public class UserRoleAssignment : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid RoleId { get; private set; }
    public Guid FacilityId { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    
    // Navigation properties
    public virtual User User { get; private set; }
    public virtual Role Role { get; private set; }
    public virtual Facility Facility { get; private set; }
    
    private UserRoleAssignment() : base() { }
    
    public static UserRoleAssignment Create(
        Guid userId,
        Guid roleId,
        Guid facilityId,
        string createdBy,
        DateTime? expiresAt = null)
    {
        return new UserRoleAssignment
        {
            UserId = userId,
            RoleId = roleId,
            FacilityId = facilityId,
            ExpiresAt = expiresAt,
            CreatedBy = createdBy
        };
    }
    
    public bool IsExpired() => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
    
    public void ExtendExpiration(DateTime newExpiresAt, string updatedBy)
    {
        if (newExpiresAt <= DateTime.UtcNow)
            throw new ArgumentException("Expiration date must be in the future", nameof(newExpiresAt));
            
        ExpiresAt = newExpiresAt;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }
}
```

---

### Integration Layer (UIL) Context

#### ApiDefinition
External API specifications in the catalog.

```csharp
public class ApiDefinition : BaseEntity
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string BaseUrl { get; private set; }
    public HttpMethod Method { get; private set; }
    public string Endpoint { get; private set; }
    public AuthType AuthType { get; private set; }
    public string? AuthConfiguration { get; private set; }    // JSON config
    public string? DefaultHeaders { get; private set; }       // JSON headers
    public int TimeoutSeconds { get; private set; }
    public int MaxRetries { get; private set; }
    public bool IsActive { get; private set; }
    
    // Navigation properties
    public virtual ICollection<IntegrationProfile> Profiles { get; private set; }
    
    private ApiDefinition() : base()
    {
        Profiles = new HashSet<IntegrationProfile>();
    }
    
    public static ApiDefinition Create(
        string name,
        string baseUrl,
        HttpMethod method,
        string endpoint,
        AuthType authType,
        string createdBy,
        string? description = null,
        int timeoutSeconds = 30,
        int maxRetries = 3)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("API name is required", nameof(name));
            
        if (string.IsNullOrWhiteSpace(baseUrl))
            throw new ArgumentException("Base URL is required", nameof(baseUrl));
            
        if (string.IsNullOrWhiteSpace(endpoint))
            throw new ArgumentException("Endpoint is required", nameof(endpoint));
        
        return new ApiDefinition
        {
            Name = name,
            Description = description,
            BaseUrl = baseUrl,
            Method = method,
            Endpoint = endpoint,
            AuthType = authType,
            TimeoutSeconds = timeoutSeconds,
            MaxRetries = maxRetries,
            IsActive = true,
            CreatedBy = createdBy
        };
    }
    
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}

public enum HttpMethod
{
    GET,
    POST,
    PUT,
    PATCH,
    DELETE
}

public enum AuthType
{
    None,
    ApiKey,
    Bearer,
    Basic,
    OAuth2
}
```

---

## Value Objects

### Address
```csharp
public class Address : ValueObject
{
    public string Street { get; private set; }
    public string City { get; private set; }
    public string State { get; private set; }
    public string PostalCode { get; private set; }
    public string Country { get; private set; }
    
    private Address() { }
    
    public static Address Create(
        string street, 
        string city, 
        string state, 
        string postalCode, 
        string country)
    {
        return new Address
        {
            Street = street,
            City = city,
            State = state,
            PostalCode = postalCode,
            Country = country
        };
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Street;
        yield return City;
        yield return State;
        yield return PostalCode;
        yield return Country;
    }
}
```

---

## Domain Events

```csharp
public abstract class DomainEvent
{
    public DateTime OccurredAt { get; }
    
    protected DomainEvent()
    {
        OccurredAt = DateTime.UtcNow;
    }
}

public class FacilityCreatedEvent : DomainEvent
{
    public Guid FacilityId { get; }
    public string FacilityName { get; }
    
    public FacilityCreatedEvent(Guid facilityId, string facilityName)
    {
        FacilityId = facilityId;
        FacilityName = facilityName;
    }
}

public class UserCreatedEvent : DomainEvent
{
    public Guid UserId { get; }
    public string Username { get; }
    
    public UserCreatedEvent(Guid userId, string username)
    {
        UserId = userId;
        Username = username;
    }
}
```

---

## Repository Interfaces

```csharp
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<T?> GetByExternalIdAsync(Guid externalId, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
}

public interface ITenantRepository<T> : IRepository<T> where T : TenantEntity
{
    Task<IEnumerable<T>> GetByFacilityAsync(Guid facilityId, CancellationToken cancellationToken = default);
}
```

---

## Next Steps

1. Implement domain entities in `Domain/Entities/`
2. Create value objects in `Domain/ValueObjects/`
3. Define domain events in `Domain/Events/`
4. Implement repository interfaces in `Domain/Interfaces/`
5. Add domain services for complex business logic

---

**Status:** Ready for implementation  
**Next Phase:** Implement Clean Architecture Backend
