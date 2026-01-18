using MediatR;

namespace ePraksa.Application.Modules.StudentInternships.Commands.Update
{
    public class UpdateStudentInternshipCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public string MotivationLetter { get; set; } = string.Empty;
    }
}
