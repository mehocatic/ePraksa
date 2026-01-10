using ePraksa.Application.Internships.DTOs;
using MediatR;

namespace ePraksa.Application.Modules.FavoriteInternships.Queries.GetAll
{
    public class GetAllFavoriteInternshipsQuery : IRequest<List<InternshipDto>>
    {
    }
}
