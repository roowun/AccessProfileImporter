using AccessProfileImporter.Api.Controllers;
using AccessProfileImporter.Api.Data;
using AccessProfileImporter.Api.Dtos;
using AccessProfileImporter.Api.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using System.Reflection;
using System.Linq.Expressions;

namespace AccessProfileImporter.Tests;

public class AddUpdateUploadTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly ProfilesController _controller;

    public AddUpdateUploadTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _controller = new ProfilesController(_unitOfWorkMock.Object, _mapperMock.Object);

        // Common setup for mapping onto existing objects
        _mapperMock.Setup(m => m.Map(It.IsAny<ProfileExcelDto>(), It.IsAny<Api.Models.Profile>()))
            .Callback<ProfileExcelDto, Api.Models.Profile>((s, d) => {
                d.Name = s.Name;
                d.Description = s.Description;
                d.ProfileId = s.ProfileId;
            });
        
        // Common setup for mapping to new objects
        _mapperMock.Setup(m => m.Map<Api.Models.Profile>(It.IsAny<ProfileExcelDto>()))
            .Returns((ProfileExcelDto s) => new Api.Models.Profile { 
                Id = s.Id ?? 0, 
                Name = s.Name, 
                Description = s.Description, 
                ProfileId = s.ProfileId 
            });
    }

    [Fact]
    public async Task Upload_Adds_All_New_Profiles_When_No_Ids_Match()
    {
        // Arrange
        var dtos = new List<ProfileExcelDto> { 
            new ProfileExcelDto { Name = "New 1", ProfileId = "P1" },
            new ProfileExcelDto { Name = "New 2", ProfileId = "P2" }
        };
        
        _unitOfWorkMock.Setup(u => u.Profiles.FindAsync(It.IsAny<Expression<Func<Api.Models.Profile, bool>>>()))
            .ReturnsAsync(new List<Api.Models.Profile>());
        _unitOfWorkMock.Setup(u => u.CompleteAsync()).ReturnsAsync(2);

        // Act
        var result = await _controller.Upload(dtos);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var val = okResult.Value;
        Assert.Equal(2, GetPropertyValue(val, "addedCount"));
        Assert.Equal(0, GetPropertyValue(val, "updatedCount"));
    }

    [Fact]
    public async Task Upload_Updates_All_Existing_Profiles_When_Ids_Match()
    {
        // Arrange
        var dtos = new List<ProfileExcelDto> { 
            new ProfileExcelDto { Id = 1, Name = "Updated 1", ProfileId = "P1" },
            new ProfileExcelDto { Id = 2, Name = "Updated 2", ProfileId = "P2" }
        };
        
        var existing1 = new Api.Models.Profile { Id = 1, Name = "Old 1", ProfileId = "P1" };
        var existing2 = new Api.Models.Profile { Id = 2, Name = "Old 2", ProfileId = "P2" };

        _unitOfWorkMock.Setup(u => u.Profiles.FindAsync(It.IsAny<Expression<Func<Api.Models.Profile, bool>>>()))
            .ReturnsAsync(new List<Api.Models.Profile> { existing1, existing2 });
        _unitOfWorkMock.Setup(u => u.CompleteAsync()).ReturnsAsync(2);

        // Act
        var result = await _controller.Upload(dtos);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var val = okResult.Value;
        Assert.Equal(0, GetPropertyValue(val, "addedCount"));
        Assert.Equal(2, GetPropertyValue(val, "updatedCount"));
        
        // Verify properties were updated
        Assert.Equal("Updated 1", existing1.Name);
        Assert.Equal("Updated 2", existing2.Name);
    }

    [Fact]
    public async Task Upload_Adds_And_Updates_Mixed_Profiles()
    {
        // Arrange
        var dtos = new List<ProfileExcelDto> { 
            new ProfileExcelDto { Id = 1, Name = "Updated 1", ProfileId = "P1" },
            new ProfileExcelDto { Id = 99, Name = "New 1", ProfileId = "P99" } // ID provided but not in DB
        };
        
        var existing1 = new Api.Models.Profile { Id = 1, Name = "Old 1", ProfileId = "P1" };

        _unitOfWorkMock.Setup(u => u.Profiles.FindAsync(It.IsAny<Expression<Func<Api.Models.Profile, bool>>>()))
            .ReturnsAsync(new List<Api.Models.Profile> { existing1 });
        _unitOfWorkMock.Setup(u => u.CompleteAsync()).ReturnsAsync(2);

        // Act
        var result = await _controller.Upload(dtos);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var val = okResult.Value;
        Assert.Equal(1, GetPropertyValue(val, "addedCount"));
        Assert.Equal(1, GetPropertyValue(val, "updatedCount"));
    }

    private object GetPropertyValue(object obj, string propertyName)
    {
        return obj.GetType().GetProperty(propertyName).GetValue(obj, null);
    }
}
