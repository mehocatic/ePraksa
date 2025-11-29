using ePraksa.Application.Modules.StudentProfile.Dtos;
using MediatR;

namespace ePraksa.Application.Modules.StudentProfile.Queries.GetAll;

public sealed record GetAllStudentProfilesQuery : IRequest<List<StudentProfileDto>>;
