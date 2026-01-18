using MediatR;

namespace ePraksa.Application.Modules.StudentInternships.Commands.Delete
{
    public class DeleteStudentInternshipCommand : IRequest<Unit>
    {
        public int Id { get; set; }
    }
}
