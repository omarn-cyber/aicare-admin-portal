using AICare.Domain.Entities;
using AICare.Domain.Interfaces;
using AICare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace AICare.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Facilities = new Repository<Facility>(_context);
        Users = new Repository<User>(_context);
        Roles = new Repository<Role>(_context);
        UserRoleAssignments = new Repository<UserRoleAssignment>(_context);
        AIProviders = new Repository<AIProvider>(_context);
        Tools = new Repository<Tool>(_context);
        Prompts = new Repository<Prompt>(_context);
        Workflows = new Repository<Workflow>(_context);
        UILConnectors = new Repository<UILConnector>(_context);
    }

    public IRepository<Facility> Facilities { get; }
    public IRepository<User> Users { get; }
    public IRepository<Role> Roles { get; }
    public IRepository<UserRoleAssignment> UserRoleAssignments { get; }
    public IRepository<AIProvider> AIProviders { get; }
    public IRepository<Tool> Tools { get; }
    public IRepository<Prompt> Prompts { get; }
    public IRepository<Workflow> Workflows { get; }
    public IRepository<UILConnector> UILConnectors { get; }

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
