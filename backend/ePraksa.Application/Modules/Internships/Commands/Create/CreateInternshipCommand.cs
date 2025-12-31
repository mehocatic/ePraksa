using MediatR;

namespace ePraksa.Application.Modules.Internships.Commands.Create
{
    // IRequest<int> znači da ova komanda vraća int (ID nove prakse)
    public class CreateInternshipCommand : IRequest<int>
    {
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
