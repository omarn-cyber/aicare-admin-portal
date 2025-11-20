using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using AICare.Application.Mappings;
using AICare.Application.Services.Implementations;
using AICare.Application.Services.Interfaces;
using System.Reflection;

namespace AICare.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // AutoMapper
        services.AddAutoMapper(typeof(ApplicationMappingProfile));

        // FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Services
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IFacilityService, FacilityService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserRoleAssignmentService, UserRoleAssignmentService>();
        services.AddScoped<IApiDefinitionService, ApiDefinitionService>();
        services.AddScoped<IIntegrationProfileService, IntegrationProfileService>();
        services.AddScoped<IFieldMappingService, FieldMappingService>();
        services.AddScoped<IPromptService, PromptService>();
        services.AddScoped<IToolService, ToolService>();
        services.AddScoped<IWorkflowService, WorkflowService>();
        services.AddScoped<IWorkflowAssignmentService, WorkflowAssignmentService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IIntegrationLogService, IntegrationLogService>();
        services.AddScoped<IAIProviderService, AIProviderService>();
        services.AddScoped<IAIQuotaService, AIQuotaService>();
        services.AddScoped<ITokenUsageLogService, TokenUsageLogService>();

        return services;
    }
}
