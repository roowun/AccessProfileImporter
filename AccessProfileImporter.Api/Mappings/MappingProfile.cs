using AccessProfileImporter.Api.Dtos;
using AutoMapper;

namespace AccessProfileImporter.Api.Mappings;

public class MappingProfile : AutoMapper.Profile
{
    public MappingProfile()
    {
        CreateMap<ProfileExcelDto, Models.Profile>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.ProfileId, opt => opt.MapFrom(src => src.ProfileId));

        CreateMap<Models.Profile, ProfileExcelDto>();
    }
}
