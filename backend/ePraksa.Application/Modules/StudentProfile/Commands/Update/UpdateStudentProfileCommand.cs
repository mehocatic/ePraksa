using ePraksa.Application.Modules.StudentProfile.Dtos;
using MediatR;

namespace ePraksa.Application.Modules.StudentProfiles.Commands.Update;

public sealed record UpdateStudentProfileCommand(
    int Id,
    string FirstName,
    string LastName,
    DateTime? BirthDate,
    string? Faculty,
    int? CityId
) : IRequest<StudentProfileDto>;
