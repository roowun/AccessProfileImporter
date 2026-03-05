using AccessProfileImporter.Api.Dtos;
using AccessProfileImporter.Api.Mappings;
using AccessProfileImporter.Api.Models;
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AccessProfileImporter.Tests;

public class MappingProfileTests
{
    private readonly IMapper _mapper;

    public MappingProfileTests()
    {
        var config = new MapperConfiguration(cfg => {
            cfg.AddProfile<MappingProfile>();
        }, NullLoggerFactory.Instance);
        _mapper = config.CreateMapper();
    }

    [Fact]
    public void Configuration_Is_Valid()
    {
        var config = new MapperConfiguration(cfg => {
            cfg.AddProfile<MappingProfile>();
        }, NullLoggerFactory.Instance);
        config.AssertConfigurationIsValid();
    }

    [Fact]
    public void ProfileExcelDto_To_Profile_Mapping_Is_Correct()
    {
        // Arrange
        var dto = new ProfileExcelDto
        {
            Id = 1,
            Name = "Test Profile",
            Description = "Test Description",
            ProfileId = "PROF-001"
        };

        // Act
        var model = _mapper.Map<Api.Models.Profile>(dto);

        // Assert
        Assert.Equal(dto.Id, model.Id);
        Assert.Equal(dto.Name, model.Name);
        Assert.Equal(dto.Description, model.Description);
        Assert.Equal(dto.ProfileId, model.ProfileId);
    }
}
