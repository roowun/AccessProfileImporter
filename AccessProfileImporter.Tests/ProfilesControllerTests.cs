using AccessProfileImporter.Api.Controllers;
using AccessProfileImporter.Api.Data;
using AccessProfileImporter.Api.Dtos;
using AccessProfileImporter.Api.Models;
using AccessProfileImporter.Api.Services;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace AccessProfileImporter.Tests;

public class ProfilesControllerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IExcelService> _excelServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly ProfilesController _controller;

    public ProfilesControllerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _excelServiceMock = new Mock<IExcelService>();
        _mapperMock = new Mock<IMapper>();
        _controller = new ProfilesController(_unitOfWorkMock.Object, _excelServiceMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Upload_Returns_Ok_When_File_Is_Valid()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(100);
        fileMock.Setup(f => f.FileName).Returns("test.xlsx");
        fileMock.Setup(f => f.OpenReadStream()).Returns(new MemoryStream());

        var dtos = new List<ProfileExcelDto> { new ProfileExcelDto() };
        var profiles = new List<Api.Models.Profile> { new Api.Models.Profile() };

        _excelServiceMock.Setup(s => s.ReadProfilesFromExcel(It.IsAny<Stream>())).Returns(dtos);
        _mapperMock.Setup(m => m.Map<IEnumerable<Api.Models.Profile>>(dtos)).Returns(profiles);
        _unitOfWorkMock.Setup(u => u.Profiles.AddRangeAsync(profiles)).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.CompleteAsync()).ReturnsAsync(1);

        // Act
        var result = await _controller.Upload(fileMock.Object);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task Download_Returns_File_Result()
    {
        // Arrange
        var profiles = new List<Api.Models.Profile> { new Api.Models.Profile() };
        var dtos = new List<ProfileExcelDto> { new ProfileExcelDto() };
        var excelData = new byte[] { 1, 2, 3 };

        _unitOfWorkMock.Setup(u => u.Profiles.GetAllAsync()).ReturnsAsync(profiles);
        _mapperMock.Setup(m => m.Map<IEnumerable<ProfileExcelDto>>(profiles)).Returns(dtos);
        _excelServiceMock.Setup(s => s.WriteProfilesToExcel(dtos)).Returns(excelData);

        // Act
        var result = await _controller.Download();

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(result);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileResult.ContentType);
        Assert.Equal("Profiles.xlsx", fileResult.FileDownloadName);
    }
}
