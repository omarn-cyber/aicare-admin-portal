using AICare.Domain.Entities;
using AICare.Domain.Interfaces;
using AICare.Infrastructure.Data;

namespace AICare.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;

        // Initialize repositories
        Users = new Repository<User>(_context);
        Facilities = new Repository<Facility>(_context);
        Roles = new Repository<Role>(_context);
        UserRoleAssignments = new Repository<UserRoleAssignment>(_context);
        ApiDefinitions = new Repository<ApiDefinition>(_context);
        IntegrationProfiles = new Repository<IntegrationProfile>(_context);
        FieldMappings = new Repository<FieldMapping>(_context);
        Prompts = new Repository<Prompt>(_context);
        Tools = new Repository<Tool>(_context);
        Workflows = new Repository<Workflow>(_context);
        WorkflowAssignments = new Repository<WorkflowAssignment>(_context);
        AuditLogs = new LogRepository<AuditLog>(_context);
        IntegrationLogs = new LogRepository<IntegrationLog>(_context);
        AIProviders = new Repository<AIProvider>(_context);
        AIQuotas = new Repository<AIQuota>(_context);
        TokenUsageLogs = new LogRepository<TokenUsageLog>(_context);
    }

    public IRepository<User> Users { get; }
    public IRepository<Facility> Facilities { get; }
    public IRepository<Role> Roles { get; }
    public IRepository<UserRoleAssignment> UserRoleAssignments { get; }
    public IRepository<ApiDefinition> ApiDefinitions { get; }
    public IRepository<IntegrationProfile> IntegrationProfiles { get; }
    public IRepository<FieldMapping> FieldMappings { get; }
    public IRepository<Prompt> Prompts { get; }
    public IRepository<Tool> Tools { get; }
    public IRepository<Workflow> Workflows { get; }
    public IRepository<WorkflowAssignment> WorkflowAssignments { get; }
    public ILogRepository<AuditLog> AuditLogs { get; }
    public ILogRepository<IntegrationLog> IntegrationLogs { get; }
    public IRepository<AIProvider> AIProviders { get; }
    public IRepository<AIQuota> AIQuotas { get; }
    public ILogRepository<TokenUsageLog> TokenUsageLogs { get; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.CommitTransactionAsync(cancellationToken);
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.RollbackTransactionAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
