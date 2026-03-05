namespace AccessProfileImporter.Api.Dtos;

public class ProfileExcelDto
{
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ProfileId { get; set; } = string.Empty;
}
