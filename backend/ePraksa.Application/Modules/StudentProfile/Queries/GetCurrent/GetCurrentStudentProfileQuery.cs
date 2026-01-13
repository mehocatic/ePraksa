using ePraksa.Application.Modules.StudentProfile.Dtos;
using MediatR;

namespace ePraksa.Application.Modules.StudentProfile.Queries.GetCurrent;

public sealed record GetCurrentStudentProfileQuery() : IRequest<StudentProfileDto>;
