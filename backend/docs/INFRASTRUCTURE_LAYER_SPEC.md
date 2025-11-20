# Infrastructure Layer Implementation Specification

## Overview

The Infrastructure layer implements data access, external services, and cross-cutting concerns using Entity Framework Core 8.

## Project Structure

```
AICare.Infrastructure/
├── Data/
│   ├── ApplicationDbContext.cs
│   ├── Configurations/
│   │   ├── FacilityConfiguration.cs
│   │   ├── UserConfiguration.cs
│   │   ├── RoleConfiguration.cs
│   │   ├── ApiDefinitionConfiguration.cs
│   │   ├── IntegrationProfileConfiguration.cs
│   │   ├── FieldMappingConfiguration.cs
│   │   ├── PromptConfiguration.cs
│   │   ├── ToolConfiguration.cs
│   │   ├── WorkflowConfiguration.cs
│   │   ├── WorkflowAssignmentConfiguration.cs
│   │   ├── AuditLogConfiguration.cs
│   │   ├── IntegrationLogConfiguration.cs
│   │   ├── AIProviderConfiguration.cs
│   │   ├── AIQuotaConfiguration.cs
│   │   └── TokenUsageLogConfiguration.cs
│   └── Migrations/
│       ├── SqlServer/
│       ├── MySQL/
│       └── PostgreSQL/
├── Repositories/
│   ├── Repository.cs
│   └── UnitOfWork.cs
├── Services/
│   ├── PasswordHasher.cs
│   ├── JwtTokenService.cs
│   └── EncryptionService.cs
└── DependencyInjection.cs
```

## 1. ApplicationDbContext

**File**: `Data/ApplicationDbContext.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets for all entities
    public DbSet<Facility> Facilities { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRoleAssignment> UserRoleAssignments { get; set; }
    public DbSet<ApiDefinition> ApiDefinitions { get; set; }
    public DbSet<IntegrationProfile> IntegrationProfiles { get; set; }
    public DbSet<FieldMapping> FieldMappings { get; set; }
    public DbSet<Prompt> Prompts { get; set; }
    public DbSet<Tool> Tools { get; set; }
    public DbSet<Workflow> Workflows { get; set; }
    public DbSet<WorkflowAssignment> WorkflowAssignments { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<IntegrationLog> IntegrationLogs { get; set; }
    public DbSet<AIProvider> AIProviders { get; set; }
    public DbSet<AIQuota> AIQuotas { get; set; }
    public DbSet<TokenUsageLog> TokenUsageLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Global query filters for multi-tenancy
        modelBuilder.Entity<User>().HasQueryFilter(u => u.IsActive);
        modelBuilder.Entity<Facility>().HasQueryFilter(f => f.IsActive);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Auto-update timestamps
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var entity = (BaseEntity)entry.Entity;
            
            if (entry.State == EntityState.Added)
            {
                entity.CreatedAt = DateTime.UtcNow;
            }
            
            entity.UpdatedAt = DateTime.UtcNow;
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
```

## 2. Entity Configurations

### Template for Entity Configuration

**File**: `Data/Configurations/{Entity}Configuration.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data.Configurations;

public class {Entity}Configuration : IEntityTypeConfiguration<{Entity}>
{
    public void Configure(EntityTypeBuilder<{Entity}> builder)
    {
        // Table name
        builder.ToTable("{entity_table_name}");

        // Primary key (internal INT)
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        // External identifier (GUID)
        builder.HasIndex(e => e.{Entity}Id)
            .IsUnique();
        builder.Property(e => e.{Entity}Id)
            .IsRequired()
            .HasDefaultValueSql("NEWID()"); // SQL Server
            // .HasDefaultValueSql("UUID()"); // MySQL
            // .HasDefaultValueSql("gen_random_uuid()"); // PostgreSQL

        // Properties
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);

        // Indexes
        builder.HasIndex(e => e.FacilityId);
        builder.HasIndex(e => e.Name);

        // Relationships
        builder.HasOne(e => e.Facility)
            .WithMany(f => f.{EntityPlural})
            .HasForeignKey(e => e.FacilityId)
            .HasPrincipalKey(f => f.FacilityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

### Specific Configurations

#### FacilityConfiguration.cs
```csharp
public class FacilityConfiguration : IEntityTypeConfiguration<Facility>
{
    public void Configure(EntityTypeBuilder<Facility> builder)
    {
        builder.ToTable("facilities");
        builder.HasKey(e => e.Id);
        builder.HasIndex(e => e.FacilityId).IsUnique();
        builder.Property(e => e.FacilityId).HasDefaultValueSql("NEWID()");
        
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.HasIndex(e => e.Name).IsUnique();
        
        builder.Property(e => e.Location).IsRequired().HasMaxLength(500);
        builder.Property(e => e.ContactEmail).IsRequired().HasMaxLength(100);
        builder.Property(e => e.ContactPhone).HasMaxLength(50);
        
        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
    }
}
```

#### UserConfiguration.cs
```csharp
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(e => e.Id);
        builder.HasIndex(e => e.UserId).IsUnique();
        builder.Property(e => e.UserId).HasDefaultValueSql("NEWID()");
        
        builder.Property(e => e.Username).IsRequired().HasMaxLength(50);
        builder.HasIndex(e => e.Username).IsUnique();
        
        builder.Property(e => e.Email).IsRequired().HasMaxLength(100);
        builder.HasIndex(e => e.Email).IsUnique();
        
        builder.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
        builder.Property(e => e.FullName).IsRequired().HasMaxLength(200);
        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
        
        // Relationships
        builder.HasOne(e => e.Facility)
            .WithMany(f => f.Users)
            .HasForeignKey(e => e.FacilityId)
            .HasPrincipalKey(f => f.FacilityId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(e => e.FacilityId);
    }
}
```

## 3. Repository Implementation

**File**: `Repositories/Repository.cs`

```csharp
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using AICare.Domain.Interfaces;
using AICare.Infrastructure.Data;

namespace AICare.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<T?> GetByExternalIdAsync(Guid externalId, CancellationToken cancellationToken = default)
    {
        var property = typeof(T).GetProperties()
            .FirstOrDefault(p => p.PropertyType == typeof(Guid) && p.Name.EndsWith("Id"));
        
        if (property == null)
            throw new InvalidOperationException($"Type {typeof(T).Name} does not have a GUID identifier property");

        var parameter = Expression.Parameter(typeof(T), "x");
        var propertyAccess = Expression.Property(parameter, property);
        var equality = Expression.Equal(propertyAccess, Expression.Constant(externalId));
        var lambda = Expression.Lambda<Func<T, bool>>(equality, parameter);

        return await _dbSet.FirstOrDefaultAsync(lambda, cancellationToken);
    }

    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(predicate).ToListAsync(cancellationToken);
    }

    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
        return entity;
    }

    public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(entities, cancellationToken);
    }

    public Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        _dbSet.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }

    public Task DeleteRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        _dbSet.RemoveRange(entities);
        return Task.CompletedTask;
    }

    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate == null 
            ? await _dbSet.CountAsync(cancellationToken)
            : await _dbSet.CountAsync(predicate, cancellationToken);
    }

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(predicate, cancellationToken);
    }
}
```

## 4. Unit of Work Implementation

**File**: `Repositories/UnitOfWork.cs`

```csharp
using Microsoft.EntityFrameworkCore.Storage;
using AICare.Domain.Interfaces;
using AICare.Domain.Entities;
using AICare.Infrastructure.Data;

namespace AICare.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    // Lazy-loaded repositories
    private IRepository<Facility>? _facilities;
    private IRepository<User>? _users;
    private IRepository<Role>? _roles;
    private IRepository<UserRoleAssignment>? _userRoleAssignments;
    private IRepository<ApiDefinition>? _apiDefinitions;
    private IRepository<IntegrationProfile>? _integrationProfiles;
    private IRepository<FieldMapping>? _fieldMappings;
    private IRepository<Prompt>? _prompts;
    private IRepository<Tool>? _tools;
    private IRepository<Workflow>? _workflows;
    private IRepository<WorkflowAssignment>? _workflowAssignments;
    private IRepository<AuditLog>? _auditLogs;
    private IRepository<IntegrationLog>? _integrationLogs;
    private IRepository<AIProvider>? _aiProviders;
    private IRepository<AIQuota>? _aiQuotas;
    private IRepository<TokenUsageLog>? _tokenUsageLogs;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    // Repository properties
    public IRepository<Facility> Facilities => _facilities ??= new Repository<Facility>(_context);
    public IRepository<User> Users => _users ??= new Repository<User>(_context);
    public IRepository<Role> Roles => _roles ??= new Repository<Role>(_context);
    public IRepository<UserRoleAssignment> UserRoleAssignments => _userRoleAssignments ??= new Repository<UserRoleAssignment>(_context);
    public IRepository<ApiDefinition> ApiDefinitions => _apiDefinitions ??= new Repository<ApiDefinition>(_context);
    public IRepository<IntegrationProfile> IntegrationProfiles => _integrationProfiles ??= new Repository<IntegrationProfile>(_context);
    public IRepository<FieldMapping> FieldMappings => _fieldMappings ??= new Repository<FieldMapping>(_context);
    public IRepository<Prompt> Prompts => _prompts ??= new Repository<Prompt>(_context);
    public IRepository<Tool> Tools => _tools ??= new Repository<Tool>(_context);
    public IRepository<Workflow> Workflows => _workflows ??= new Repository<Workflow>(_context);
    public IRepository<WorkflowAssignment> WorkflowAssignments => _workflowAssignments ??= new Repository<WorkflowAssignment>(_context);
    public IRepository<AuditLog> AuditLogs => _auditLogs ??= new Repository<AuditLog>(_context);
    public IRepository<IntegrationLog> IntegrationLogs => _integrationLogs ??= new Repository<IntegrationLog>(_context);
    public IRepository<AIProvider> AIProviders => _aiProviders ??= new Repository<AIProvider>(_context);
    public IRepository<AIQuota> AIQuotas => _aiQuotas ??= new Repository<AIQuota>(_context);
    public IRepository<TokenUsageLog> TokenUsageLogs => _tokenUsageLogs ??= new Repository<TokenUsageLog>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
```

## 5. Supporting Services

### PasswordHasher.cs
```csharp
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace AICare.Infrastructure.Services;

public class PasswordHasher
{
    public string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(128 / 8);
        
        string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: password,
            salt: salt,
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 100000,
            numBytesRequested: 256 / 8));
        
        return $"{Convert.ToBase64String(salt)}.{hashed}";
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        var parts = hashedPassword.Split('.');
        if (parts.Length != 2) return false;
        
        var salt = Convert.FromBase64String(parts[0]);
        var hash = parts[1];
        
        string providedHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: providedPassword,
            salt: salt,
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 100000,
            numBytesRequested: 256 / 8));
        
        return hash == providedHash;
    }
}
```

## 6. Dependency Injection

**File**: `DependencyInjection.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AICare.Domain.Interfaces;
using AICare.Infrastructure.Data;
using AICare.Infrastructure.Repositories;
using AICare.Infrastructure.Services;

namespace AICare.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        var dbProvider = configuration.GetValue<string>("DatabaseProvider") ?? "SqlServer";
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        switch (dbProvider.ToLower())
        {
            case "sqlserver":
                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlServer(connectionString));
                break;
            case "mysql":
                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
                break;
            case "postgresql":
                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseNpgsql(connectionString));
                break;
            default:
                throw new InvalidOperationException($"Unsupported database provider: {dbProvider}");
        }

        // Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // Services
        services.AddSingleton<PasswordHasher>();

        return services;
    }
}
```

## 7. Project File

**File**: `AICare.Infrastructure.csproj`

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
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0" />
    <PackageReference Include="Pomelo.EntityFrameworkCore.MySql" Version="8.0.0" />
    <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.0.0" />
    <PackageReference Include="Microsoft.AspNetCore.Cryptography.KeyDerivation" Version="8.0.0" />
  </ItemGroup>

</Project>
```

---

## Next Steps

1. Create all entity configurations (16 files)
2. Generate initial migration for each database provider
3. Create seed data scripts
4. Implement integration tests for repositories

---

*Part of AI-Care Platform Core v1.0 - Infrastructure Layer*
