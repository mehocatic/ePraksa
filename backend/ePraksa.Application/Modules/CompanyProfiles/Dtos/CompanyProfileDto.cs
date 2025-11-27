namespace ePraksa.Application.Modules.CompanyProfiles.Dtos;

public class CompanyProfileDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Website { get; set; }
    public int? CityId { get; set; }
    public string? CityName { get; set; }
    public int UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
}
