using MediatR;
using ePraksa.Application.Internships.DTOs;

namespace ePraksa.Application.Internships.Queries.GetAll
{
    public class GetAllInternshipsQuery : IRequest<List<InternshipDto>>
    {
        public int? CompanyId { get; set; }
        public string? SearchTerm { get; set; }
        public bool OnlyActive { get; set; } = false;
        public string? Location { get; set; }       
        public int? DurationMin { get; set; }        
    }
}
