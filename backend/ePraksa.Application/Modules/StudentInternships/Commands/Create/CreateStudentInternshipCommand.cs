using MediatR;

namespace ePraksa.Application.Modules.StudentInternships.Commands.Create
{
    public class CreateStudentInternshipCommand : IRequest<int>
    {
        public int InternshipId { get; set; }
        public string MotivationLetter { get; set; } = string.Empty;
    }
}
