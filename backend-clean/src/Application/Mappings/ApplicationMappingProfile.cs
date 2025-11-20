using AutoMapper;
using AICare.Application.DTOs.Facilities;
using AICare.Application.DTOs.Users;
using AICare.Application.DTOs.Roles;
using AICare.Application.DTOs.AIProvider;
using AICare.Application.DTOs.Tool;
using AICare.Application.DTOs.Prompt;
using AICare.Application.DTOs.Workflow;
using AICare.Application.DTOs.UILConnector;
using AICare.Domain.Entities;

namespace AICare.Application.Mappings;

public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        // Facility mappings
        CreateMap<Facility, FacilityDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ExternalId));

        CreateMap<CreateFacilityDto, Facility>();
        CreateMap<UpdateFacilityDto, Facility>();

        // User mappings
        CreateMap<User, UserDto>();
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();

        // Role mappings
        CreateMap<Role, RoleDto>();
        CreateMap<CreateRoleDto, Role>();
        CreateMap<UpdateRoleDto, Role>();

        // AIProvider mappings
        CreateMap<AIProvider, AIProviderDto>();
        CreateMap<CreateAIProviderDto, AIProvider>();
        CreateMap<UpdateAIProviderDto, AIProvider>();

        // Tool mappings
        CreateMap<Tool, ToolDto>();
        CreateMap<CreateToolDto, Tool>();
        CreateMap<UpdateToolDto, Tool>();

        // Prompt mappings
        CreateMap<Prompt, PromptDto>();
        CreateMap<CreatePromptDto, Prompt>();
        CreateMap<UpdatePromptDto, Prompt>();

        // Workflow mappings
        CreateMap<Workflow, WorkflowDto>();
        CreateMap<CreateWorkflowDto, Workflow>();
        CreateMap<UpdateWorkflowDto, Workflow>();

        // UILConnector mappings
        CreateMap<UILConnector, UILConnectorDto>();
        CreateMap<CreateUILConnectorDto, UILConnector>();
        CreateMap<UpdateUILConnectorDto, UILConnector>();
        CreateMap<APIEndpoint, APIEndpointDto>().ReverseMap();
    }
}
