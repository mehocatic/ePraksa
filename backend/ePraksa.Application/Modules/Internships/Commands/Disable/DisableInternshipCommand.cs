using MediatR;

namespace ePraksa.Application.Modules.Internships.Commands.Disable
{
    public class DisableInternshipCommand : IRequest<Unit>
    {
        public int Id { get; set; }

        public DisableInternshipCommand(int id)
        {
            Id = id;
        }
    }
}
