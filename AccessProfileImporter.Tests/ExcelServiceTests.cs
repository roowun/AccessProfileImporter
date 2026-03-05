using AccessProfileImporter.Api.Dtos;
using AccessProfileImporter.Api.Services;
using ClosedXML.Excel;
using Xunit;

namespace AccessProfileImporter.Tests;

public class ExcelServiceTests
{
    private readonly IExcelService _excelService;

    public ExcelServiceTests()
    {
        _excelService = new ExcelService();
    }

    [Fact]
    public void ReadProfilesFromExcel_Returns_Correct_Data()
    {
        // Arrange
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Profiles");
        worksheet.Cell(1, 1).Value = "Id";
        worksheet.Cell(1, 2).Value = "Name";
        worksheet.Cell(1, 3).Value = "Description";
        worksheet.Cell(1, 4).Value = "ProfileId";

        worksheet.Cell(2, 1).Value = 1;
        worksheet.Cell(2, 2).Value = "Test Name";
        worksheet.Cell(2, 3).Value = "Test Description";
        worksheet.Cell(2, 4).Value = "PROF-001";

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        // Act
        var result = _excelService.ReadProfilesFromExcel(stream).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
        Assert.Equal("Test Name", result[0].Name);
        Assert.Equal("Test Description", result[0].Description);
        Assert.Equal("PROF-001", result[0].ProfileId);
    }
}
