using Microsoft.EntityFrameworkCore;
using AICare.Domain.Entities;

namespace AICare.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // User Management
    public DbSet<User> Users => Set<User>();
    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRoleAssignment> UserRoleAssignments => Set<UserRoleAssignment>();

    // UIL (Universal Integration Layer)
    public DbSet<ApiDefinition> ApiDefinitions => Set<ApiDefinition>();
    public DbSet<IntegrationProfile> IntegrationProfiles => Set<IntegrationProfile>();
    public DbSet<FieldMapping> FieldMappings => Set<FieldMapping>();
    public DbSet<IntegrationLog> IntegrationLogs => Set<IntegrationLog>();

    // ACE (AI Conversation Engine)
    public DbSet<Prompt> Prompts => Set<Prompt>();
    public DbSet<Tool> Tools => Set<Tool>();
    public DbSet<Workflow> Workflows => Set<Workflow>();
    public DbSet<WorkflowAssignment> WorkflowAssignments => Set<WorkflowAssignment>();

    // AI Provider Management
    public DbSet<AIProvider> AIProviders => Set<AIProvider>();
    public DbSet<AIQuota> AIQuotas => Set<AIQuota>();
    public DbSet<TokenUsageLog> TokenUsageLogs => Set<TokenUsageLog>();

    // Audit
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations from assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
