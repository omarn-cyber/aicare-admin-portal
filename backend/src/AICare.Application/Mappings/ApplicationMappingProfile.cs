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
        CreateMap<Prompt, PromptDto>()
            .ForMember(dest => dest.PromptText, opt => opt.MapFrom(src => src.Content));
        CreateMap<CreatePromptDto, Prompt>()
            .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.PromptText));
        CreateMap<UpdatePromptDto, Prompt>()
            .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.PromptText))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Tool mappings
        CreateMap<Tool, ToolDto>()
            .ForMember(dest => dest.FunctionSchema, opt => opt.MapFrom(src => src.Config));
        CreateMap<CreateToolDto, Tool>()
            .ForMember(dest => dest.Config, opt => opt.MapFrom(src => src.FunctionSchema));
        CreateMap<UpdateToolDto, Tool>()
            .ForMember(dest => dest.Config, opt => opt.MapFrom(src => src.FunctionSchema))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Workflow mappings
        CreateMap<Workflow, WorkflowDto>()
            .ForMember(dest => dest.Steps, opt => opt.MapFrom(src => src.Description));
        CreateMap<CreateWorkflowDto, Workflow>()
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Steps));
        CreateMap<UpdateWorkflowDto, Workflow>()
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Steps))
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
        CreateMap<AIProvider, AIProviderDto>()
            .ForMember(dest => dest.ProviderName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.ApiKey, opt => opt.MapFrom(src => src.ApiKeyEncrypted));
        CreateMap<CreateAIProviderDto, AIProvider>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.ProviderName))
            .ForMember(dest => dest.ApiKeyEncrypted, opt => opt.MapFrom(src => src.ApiKey));
        CreateMap<UpdateAIProviderDto, AIProvider>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.ProviderName))
            .ForMember(dest => dest.ApiKeyEncrypted, opt => opt.MapFrom(src => src.ApiKey))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // AIQuota mappings
        CreateMap<AIQuota, AIQuotaDto>()
            .ForMember(dest => dest.TokenLimit, opt => opt.MapFrom(src => src.MaxTokens))
            .ForMember(dest => dest.TokensUsed, opt => opt.MapFrom(src => src.UsedTokens))
            .ForMember(dest => dest.ResetPeriod, opt => opt.MapFrom(src => src.QuotaType))
            .ForMember(dest => dest.LastReset, opt => opt.MapFrom(src => src.ResetAt));
        CreateMap<CreateAIQuotaDto, AIQuota>()
            .ForMember(dest => dest.MaxTokens, opt => opt.MapFrom(src => src.TokenLimit))
            .ForMember(dest => dest.UsedTokens, opt => opt.MapFrom(src => src.TokensUsed))
            .ForMember(dest => dest.QuotaType, opt => opt.MapFrom(src => src.ResetPeriod))
            .ForMember(dest => dest.ResetAt, opt => opt.MapFrom(src => src.LastReset));
        CreateMap<UpdateAIQuotaDto, AIQuota>()
            .ForMember(dest => dest.MaxTokens, opt => opt.MapFrom(src => src.TokenLimit))
            .ForMember(dest => dest.UsedTokens, opt => opt.MapFrom(src => src.TokensUsed))
            .ForMember(dest => dest.QuotaType, opt => opt.MapFrom(src => src.ResetPeriod))
            .ForMember(dest => dest.ResetAt, opt => opt.MapFrom(src => src.LastReset))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // TokenUsageLog mappings
        CreateMap<TokenUsageLog, TokenUsageLogDto>();
        CreateMap<CreateTokenUsageLogDto, TokenUsageLog>();
        CreateMap<UpdateTokenUsageLogDto, TokenUsageLog>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
