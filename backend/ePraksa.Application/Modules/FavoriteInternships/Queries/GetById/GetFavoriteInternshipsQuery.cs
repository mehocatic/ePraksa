using ePraksa.Application.Internships.DTOs;
using MediatR;

namespace ePraksa.Application.Modules.FavoriteInternships.Queries.GetById
{
    public class GetFavoriteInternshipByIdQuery : IRequest<InternshipDto>
    {
        public int InternshipId { get; set; }

        public GetFavoriteInternshipByIdQuery(int internshipId)
        {
            InternshipId = internshipId;
        }
    }
}
