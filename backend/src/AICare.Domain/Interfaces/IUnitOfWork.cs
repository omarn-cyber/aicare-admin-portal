namespace AICare.Domain.Interfaces;

using AICare.Domain.Entities;

/// <summary>
/// Unit of Work pattern interface for transaction management
/// </summary>
public interface IUnitOfWork : IDisposable
{
    // Repository properties for all entities
    IRepository<Facility> Facilities { get; }
    IRepository<User> Users { get; }
    IRepository<Role> Roles { get; }
    IRepository<UserRoleAssignment> UserRoleAssignments { get; }
    IRepository<ApiDefinition> ApiDefinitions { get; }
    IRepository<IntegrationProfile> IntegrationProfiles { get; }
    IRepository<FieldMapping> FieldMappings { get; }
    IRepository<Prompt> Prompts { get; }
    IRepository<Tool> Tools { get; }
    IRepository<Workflow> Workflows { get; }
    IRepository<WorkflowAssignment> WorkflowAssignments { get; }
    ILogRepository<AuditLog> AuditLogs { get; }
    ILogRepository<IntegrationLog> IntegrationLogs { get; }
    IRepository<AIProvider> AIProviders { get; }
    IRepository<AIQuota> AIQuotas { get; }
    ILogRepository<TokenUsageLog> TokenUsageLogs { get; }

    /// <summary>
    /// Save all changes to the database
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begin a database transaction
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Commit the current transaction
    /// </summary>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rollback the current transaction
    /// </summary>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
