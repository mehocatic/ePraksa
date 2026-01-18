using MediatR;
using ePraksa.Application.Modules.StudentInternships.Dtos;

namespace ePraksa.Application.Modules.StudentInternships.Queries.GetAll
{
    public class GetAllStudentInternshipsQuery : IRequest<List<StudentInternshipDto>>
    {
    }
}
