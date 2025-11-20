using AICare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AICare.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRoleAssignment> UserRoleAssignments => Set<UserRoleAssignment>();
    public DbSet<AIProvider> AIProviders => Set<AIProvider>();
    public DbSet<Tool> Tools => Set<Tool>();
    public DbSet<Prompt> Prompts => Set<Prompt>();
    public DbSet<Workflow> Workflows => Set<Workflow>();
    public DbSet<UILConnector> UILConnectors => Set<UILConnector>();
    public DbSet<CustomParameter> CustomParameters => Set<CustomParameter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Global query filter for soft delete
        modelBuilder.Entity<Facility>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Role>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<UserRoleAssignment>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<AIProvider>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Tool>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Prompt>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Workflow>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<UILConnector>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<CustomParameter>().HasQueryFilter(e => !e.IsDeleted);
    }
}
