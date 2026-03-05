using AccessProfileImporter.Api.Controllers;
using AccessProfileImporter.Api.Data;
using AccessProfileImporter.Api.Dtos;
using AccessProfileImporter.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace AccessProfileImporter.Tests;

public class IntegrationTests
{
    [Fact]
    public async Task Full_Flow_Integration_Test()
    {
        // 1. Setup in-memory DB and Controller
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid().ToString())
            .Options;

        using var context = new AppDbContext(options);
        var unitOfWork = new UnitOfWork(context);
        var config = new AutoMapper.MapperConfiguration(cfg => {
            cfg.AddProfile<Api.Mappings.MappingProfile>();
        }, NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();
        
        // ProfilesController needs IExcelService too (even if not used in Upload anymore)
        // Wait, I removed IExcelService from ProfilesController in previous track. 
        // Let's check current ProfilesController constructor.
        var controller = new ProfilesController(unitOfWork, mapper);

        // 2. Initial Upload (Pure Add)
        var profilesToUpload = new List<ProfileExcelDto>
        {
            new ProfileExcelDto { Name = "Flow 1", Description = "Desc 1", ProfileId = "P101" },
            new ProfileExcelDto { Name = "Flow 2", Description = "Desc 2", ProfileId = "P102" }
        };

        var result1 = await controller.Upload(profilesToUpload);
        var okResult1 = Assert.IsType<OkObjectResult>(result1);
        Assert.Equal(2, GetPropertyValue(okResult1.Value, "addedCount"));
        Assert.Equal(0, GetPropertyValue(okResult1.Value, "updatedCount"));

        // 3. Verify DB content and get IDs
        var dbProfiles = (await unitOfWork.Profiles.GetAllAsync()).ToList();
        Assert.Equal(2, dbProfiles.Count);
        var p1 = dbProfiles.First(p => p.ProfileId == "P101");
        var p2 = dbProfiles.First(p => p.ProfileId == "P102");

        // 4. Second Upload (One Update, One New)
        var profilesToUpload2 = new List<ProfileExcelDto>
        {
            new ProfileExcelDto { Id = p1.Id, Name = "Flow 1 Updated", Description = "Desc 1", ProfileId = "P101" },
            new ProfileExcelDto { Name = "Flow 3", Description = "Desc 3", ProfileId = "P103" }
        };

        var result2 = await controller.Upload(profilesToUpload2);
        var okResult2 = Assert.IsType<OkObjectResult>(result2);
        Assert.Equal(1, GetPropertyValue(okResult2.Value, "addedCount"));
        Assert.Equal(1, GetPropertyValue(okResult2.Value, "updatedCount"));

        // 5. Final verification
        var finalDbProfiles = (await unitOfWork.Profiles.GetAllAsync()).ToList();
        Assert.Equal(3, finalDbProfiles.Count);
        Assert.Equal("Flow 1 Updated", finalDbProfiles.First(p => p.Id == p1.Id).Name);
        Assert.Contains(finalDbProfiles, p => p.ProfileId == "P103");
    }

    private object GetPropertyValue(object obj, string propertyName)
    {
        return obj.GetType().GetProperty(propertyName).GetValue(obj, null);
    }
}
