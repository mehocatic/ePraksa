using MediatR;

namespace ePraksa.Application.Modules.FavoriteInternships.Commands.Create
{
    public class CreateFavoriteInternshipCommand : IRequest<int>
    {
        public int InternshipId { get; set; }
    }
}
