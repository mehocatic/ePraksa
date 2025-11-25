using MediatR;

namespace ePraksa.Application.Modules.Internships.Commands.Enable
{
    public class EnableInternshipCommand : IRequest<Unit>
    {
        public int Id { get; set; }

        public EnableInternshipCommand(int id)
        {
            Id = id;
        }
    }
}
