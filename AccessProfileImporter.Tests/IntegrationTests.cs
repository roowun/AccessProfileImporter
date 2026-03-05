using AccessProfileImporter.Api.Data;
using AccessProfileImporter.Api.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AccessProfileImporter.Tests;

public class IntegrationTests
{
    [Fact]
    public async Task Full_Flow_Integration_Test()
    {
        // 1. Setup in-memory DB
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid().ToString())
            .Options;

        using var context = new AppDbContext(options);
        var unitOfWork = new UnitOfWork(context);
        var config = new AutoMapper.MapperConfiguration(cfg => {
            cfg.AddProfile<Api.Mappings.MappingProfile>();
        }, NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();

        // 2. Simulate Frontend: Create DTOs from scratch (as if parsed from Excel)
        var profilesToUpload = new List<ProfileExcelDto>
        {
            new ProfileExcelDto { Id = 101, Name = "Flow 1", Description = "Desc 1", ProfileId = "P101" }
        };

        // 3. Simulate Upload (Map -> Save)
        var models = mapper.Map<IEnumerable<Api.Models.Profile>>(profilesToUpload);
        await unitOfWork.Profiles.AddRangeAsync(models);
        await unitOfWork.CompleteAsync();

        // 4. Verify DB content
        var dbProfiles = await unitOfWork.Profiles.GetAllAsync();
        Assert.Single(dbProfiles);
        Assert.Equal("Flow 1", dbProfiles.First().Name);

        // 5. Simulate Download (Get -> Map)
        var allProfiles = await unitOfWork.Profiles.GetAllAsync();
        var downloadDtos = mapper.Map<IEnumerable<ProfileExcelDto>>(allProfiles).ToList();

        // 6. Verify Downloaded data
        Assert.Single(downloadDtos);
        Assert.Equal("Flow 1", downloadDtos[0].Name);
        Assert.Equal("P101", downloadDtos[0].ProfileId);
    }
}
