using AccessProfileImporter.Api.Dtos;
using AutoMapper;

namespace AccessProfileImporter.Api.Mappings;

public class MappingProfile : AutoMapper.Profile
{
    public MappingProfile()
    {
        CreateMap<ProfileExcelDto, Models.Profile>();

        CreateMap<Models.Profile, ProfileExcelDto>();
    }
}
