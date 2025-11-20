using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AICare.Domain.Interfaces;
using AICare.Infrastructure.Data;
using AICare.Infrastructure.Repositories;

namespace AICare.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Get database provider from configuration
        var dbProvider = configuration.GetValue<string>("DatabaseProvider") ?? "SqlServer";
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        // Configure DbContext based on provider
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            switch (dbProvider.ToLower())
            {
                case "sqlserver":
                    options.UseSqlServer(connectionString, 
                        b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
                    break;

                case "mysql":
                    var serverVersion = ServerVersion.AutoDetect(connectionString);
                    options.UseMySql(connectionString, serverVersion,
                        b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
                    break;

                case "postgresql":
                    options.UseNpgsql(connectionString,
                        b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
                    break;

                default:
                    throw new InvalidOperationException($"Unsupported database provider: {dbProvider}");
            }

            // Enable sensitive data logging in development
            if (configuration.GetValue<bool>("Logging:EnableSensitiveDataLogging"))
            {
                options.EnableSensitiveDataLogging();
            }
        });

        // Register Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
