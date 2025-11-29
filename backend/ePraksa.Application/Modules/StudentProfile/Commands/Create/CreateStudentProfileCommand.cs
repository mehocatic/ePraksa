using ePraksa.Application.Modules.StudentProfile.Dtos;
using MediatR;

namespace ePraksa.Application.Modules.StudentProfile.Commands.Create;

public sealed record CreateStudentProfileCommand(
    int UserId,
    string FirstName,
    string LastName,
    DateTime? BirthDate,
    string? Faculty,
    int? CityId
) : IRequest<StudentProfileDto>;
