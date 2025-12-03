using MediatR;

namespace ePraksa.Application.Modules.Internships.Commands.UpdateInternship
{
    public class UpdateInternshipCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DurationMonths { get; set; }
        public string? Location { get; set; }
        public DateTime? DateEnd { get; set; }
        public bool IsActive { get; set; }

        
        public List<int> TechnologyIds { get; set; } = new List<int>();
    }
}
