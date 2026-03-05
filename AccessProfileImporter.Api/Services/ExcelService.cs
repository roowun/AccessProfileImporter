using AccessProfileImporter.Api.Dtos;
using ClosedXML.Excel;

namespace AccessProfileImporter.Api.Services;

public class ExcelService : IExcelService
{
    public IEnumerable<ProfileExcelDto> ReadProfilesFromExcel(Stream excelStream)
    {
        var profiles = new List<ProfileExcelDto>();
        using var workbook = new XLWorkbook(excelStream);
        var worksheet = workbook.Worksheet(1);
        var range = worksheet.RangeUsed();
        if (range == null) return profiles;

        var rows = range.RowsUsed().Skip(1); // Skip header

        foreach (var row in rows)
        {
            profiles.Add(new ProfileExcelDto
            {
                Id = row.Cell(1).GetValue<int?>(),
                Name = row.Cell(2).GetValue<string>(),
                Description = row.Cell(3).GetValue<string>(),
                ProfileId = row.Cell(4).GetValue<string>()
            });
        }

        return profiles;
    }

    public byte[] WriteProfilesToExcel(IEnumerable<ProfileExcelDto> profiles)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Profiles");
        worksheet.Cell(1, 1).Value = "Id";
        worksheet.Cell(1, 2).Value = "Name";
        worksheet.Cell(1, 3).Value = "Description";
        worksheet.Cell(1, 4).Value = "ProfileId";

        var row = 2;
        foreach (var profile in profiles)
        {
            worksheet.Cell(row, 1).Value = profile.Id;
            worksheet.Cell(row, 2).Value = profile.Name;
            worksheet.Cell(row, 3).Value = profile.Description;
            worksheet.Cell(row, 4).Value = profile.ProfileId;
            row++;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
