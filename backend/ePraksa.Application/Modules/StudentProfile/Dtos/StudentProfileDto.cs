namespace ePraksa.Application.Modules.StudentProfile.Dtos;

public sealed class StudentProfileDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateTime? BirthDate { get; set; }
    public string? Faculty { get; set; }
    public int? CityId { get; set; }
    public List<string> Technologies { get; set; } = new();
    public string? CvFilePath { get; set; }
    public string? CvFileName { get; set; }
    public DateTime? CvUploadDate { get; set; }
}
