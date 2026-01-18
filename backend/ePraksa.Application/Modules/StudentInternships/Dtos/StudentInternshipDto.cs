namespace ePraksa.Application.Modules.StudentInternships.Dtos
{
    public class StudentInternshipDto
    {
        public int Id { get; set; }
        public int InternshipId { get; set; }
        public string InternshipName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int DurationMonths { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
        public string? MotivationLetter { get; set; }
    }
}
