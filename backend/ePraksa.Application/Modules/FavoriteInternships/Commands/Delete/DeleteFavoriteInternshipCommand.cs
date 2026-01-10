using MediatR;

namespace ePraksa.Application.Modules.FavoriteInternships.Commands.Delete
{
    public class DeleteFavoriteInternshipCommand : IRequest
    {
        public int InternshipId { get; set; }

        public DeleteFavoriteInternshipCommand(int internshipId)
        {
            InternshipId = internshipId;
        }
    }
}
