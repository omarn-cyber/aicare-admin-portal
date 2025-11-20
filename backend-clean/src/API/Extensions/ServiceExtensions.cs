using AICare.Application.Mappings;
using AICare.Application.Services.Implementations;
using AICare.Application.Services.Interfaces;
using AICare.Domain.Interfaces;
using AICare.Infrastructure.Data;
using AICare.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AICare.API.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // AutoMapper
        services.AddAutoMapper(typeof(ApplicationMappingProfile));

        // Application Services
        services.AddScoped<IFacilityService, FacilityService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IAIProviderService, AIProviderService>();
        services.AddScoped<IToolService, ToolService>();
        services.AddScoped<IPromptService, PromptService>();
        services.AddScoped<IWorkflowService, WorkflowService>();
        services.AddScoped<IUILConnectorService, UILConnectorService>();

        // HttpClient for UIL connector testing
        services.AddHttpClient();

        return services;
    }

    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=aicare_platform;Username=aicare_admin;Password=aicare_secure_2024";

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services
        services.AddScoped<IPasswordHasher, AICare.Infrastructure.Services.PasswordHasher>();

        return services;
    }

    public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", builder =>
            {
                builder
                    .SetIsOriginAllowed(_ => true) // Allow all origins for now
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            });
        });

        return services;
    }
}
