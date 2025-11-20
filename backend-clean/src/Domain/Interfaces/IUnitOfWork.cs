using AICare.Domain.Entities;

namespace AICare.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Facility> Facilities { get; }
    IRepository<User> Users { get; }
    IRepository<Role> Roles { get; }
    IRepository<UserRoleAssignment> UserRoleAssignments { get; }
    IRepository<AIProvider> AIProviders { get; }
    IRepository<Tool> Tools { get; }
    IRepository<Prompt> Prompts { get; }
    IRepository<Workflow> Workflows { get; }
    IRepository<UILConnector> UILConnectors { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
