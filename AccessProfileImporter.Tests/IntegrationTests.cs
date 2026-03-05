using AccessProfileImporter.Api.Data;
using AccessProfileImporter.Api.Dtos;
using AccessProfileImporter.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using ClosedXML.Excel;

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
        var excelService = new ExcelService();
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

        // 5. Simulate Download (Get -> Map -> Write)
        var allProfiles = await unitOfWork.Profiles.GetAllAsync();
        var downloadDtos = mapper.Map<IEnumerable<ProfileExcelDto>>(allProfiles);
        var downloadBytes = excelService.WriteProfilesToExcel(downloadDtos);

        // 6. Verify Downloaded data by reading it manually
        using var downloadStream = new MemoryStream(downloadBytes);
        using var workbook = new XLWorkbook(downloadStream);
        var worksheet = workbook.Worksheet(1);
        
        Assert.Equal("Flow 1", worksheet.Cell(2, 2).GetValue<string>());
        Assert.Equal("P101", worksheet.Cell(2, 4).GetValue<string>());
    }
}
