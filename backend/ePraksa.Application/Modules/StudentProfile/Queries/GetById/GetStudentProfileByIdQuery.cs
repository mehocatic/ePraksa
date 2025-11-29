using ePraksa.Application.Modules.StudentProfile.Dtos;
using MediatR;

namespace ePraksa.Application.Modules.StudentProfile.Queries.GetById;

public sealed record GetStudentProfileByIdQuery(int Id) : IRequest<StudentProfileDto>;
