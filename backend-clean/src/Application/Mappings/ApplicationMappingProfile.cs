using AutoMapper;
using AICare.Application.DTOs.Facilities;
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
    }
}
