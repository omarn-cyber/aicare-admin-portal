using AutoMapper;
using AICare.Application.DTOs.Users;
using AICare.Application.DTOs.Facilities;
using AICare.Application.DTOs.Roles;
using AICare.Application.DTOs.UserRoleAssignments;
using AICare.Application.DTOs.ApiDefinitions;
using AICare.Application.DTOs.IntegrationProfiles;
using AICare.Application.DTOs.FieldMappings;
using AICare.Application.DTOs.Prompts;
using AICare.Application.DTOs.Tools;
using AICare.Application.DTOs.Workflows;
using AICare.Application.DTOs.WorkflowAssignments;
using AICare.Application.DTOs.AuditLogs;
using AICare.Application.DTOs.IntegrationLogs;
using AICare.Application.DTOs.AIProviders;
using AICare.Application.DTOs.AIQuotas;
using AICare.Application.DTOs.TokenUsageLogs;
using AICare.Domain.Entities;

namespace AICare.Application.Mappings;

public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>();
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Facility mappings
        CreateMap<Facility, FacilityDto>();
        CreateMap<CreateFacilityDto, Facility>();
        CreateMap<UpdateFacilityDto, Facility>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Role mappings
        CreateMap<Role, RoleDto>();
        CreateMap<CreateRoleDto, Role>();
        CreateMap<UpdateRoleDto, Role>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // UserRoleAssignment mappings
        CreateMap<UserRoleAssignment, UserRoleAssignmentDto>();
        CreateMap<CreateUserRoleAssignmentDto, UserRoleAssignment>();
        CreateMap<UpdateUserRoleAssignmentDto, UserRoleAssignment>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // ApiDefinition mappings
        CreateMap<ApiDefinition, ApiDefinitionDto>();
        CreateMap<CreateApiDefinitionDto, ApiDefinition>();
        CreateMap<UpdateApiDefinitionDto, ApiDefinition>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // IntegrationProfile mappings
        CreateMap<IntegrationProfile, IntegrationProfileDto>();
        CreateMap<CreateIntegrationProfileDto, IntegrationProfile>();
        CreateMap<UpdateIntegrationProfileDto, IntegrationProfile>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // FieldMapping mappings
        CreateMap<FieldMapping, FieldMappingDto>();
        CreateMap<CreateFieldMappingDto, FieldMapping>();
        CreateMap<UpdateFieldMappingDto, FieldMapping>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Prompt mappings
        CreateMap<Prompt, PromptDto>();
        CreateMap<CreatePromptDto, Prompt>();
        CreateMap<UpdatePromptDto, Prompt>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Tool mappings
        CreateMap<Tool, ToolDto>();
        CreateMap<CreateToolDto, Tool>();
        CreateMap<UpdateToolDto, Tool>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Workflow mappings
        CreateMap<Workflow, WorkflowDto>();
        CreateMap<CreateWorkflowDto, Workflow>();
        CreateMap<UpdateWorkflowDto, Workflow>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // WorkflowAssignment mappings
        CreateMap<WorkflowAssignment, WorkflowAssignmentDto>();
        CreateMap<CreateWorkflowAssignmentDto, WorkflowAssignment>();
        CreateMap<UpdateWorkflowAssignmentDto, WorkflowAssignment>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // AuditLog mappings
        CreateMap<AuditLog, AuditLogDto>();
        CreateMap<CreateAuditLogDto, AuditLog>();
        CreateMap<UpdateAuditLogDto, AuditLog>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // IntegrationLog mappings
        CreateMap<IntegrationLog, IntegrationLogDto>();
        CreateMap<CreateIntegrationLogDto, IntegrationLog>();
        CreateMap<UpdateIntegrationLogDto, IntegrationLog>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // AIProvider mappings
        CreateMap<AIProvider, AIProviderDto>();
        CreateMap<CreateAIProviderDto, AIProvider>();
        CreateMap<UpdateAIProviderDto, AIProvider>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // AIQuota mappings
        CreateMap<AIQuota, AIQuotaDto>();
        CreateMap<CreateAIQuotaDto, AIQuota>();
        CreateMap<UpdateAIQuotaDto, AIQuota>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // TokenUsageLog mappings
        CreateMap<TokenUsageLog, TokenUsageLogDto>();
        CreateMap<CreateTokenUsageLogDto, TokenUsageLog>();
        CreateMap<UpdateTokenUsageLogDto, TokenUsageLog>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
