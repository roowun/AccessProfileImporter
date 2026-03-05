namespace AccessProfileImporter.Api.Models;

public class Profile
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ProfileId { get; set; } = string.Empty;
}
