using AccessProfileImporter.Api.Dtos;

namespace AccessProfileImporter.Api.Services;

public interface IExcelService
{
    byte[] WriteProfilesToExcel(IEnumerable<ProfileExcelDto> profiles);
}
