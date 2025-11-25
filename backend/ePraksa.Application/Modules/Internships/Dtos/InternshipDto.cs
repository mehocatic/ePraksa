namespace ePraksa.Application.Internships.DTOs
{
    public class InternshipDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DurationMonths { get; set; }
        public string? Location { get; set; }
        public DateTime DatePosted { get; set; }
        public DateTime? DateEnd { get; set; }
        public bool IsActive { get; set; }

     
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;

       
        public List<string> TechnologyNames { get; set; } = new List<string>();
    }
}
