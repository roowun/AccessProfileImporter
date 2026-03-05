using AccessProfileImporter.Api.Dtos;

namespace AccessProfileImporter.Api.Services;

public interface IExcelService
{
    IEnumerable<ProfileExcelDto> ReadProfilesFromExcel(Stream excelStream);
    byte[] WriteProfilesToExcel(IEnumerable<ProfileExcelDto> profiles);
}
