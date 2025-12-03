using MediatR;

namespace ePraksa.Application.Modules.StudentProfile.Commands.Delete;

public sealed record DeleteStudentProfileCommand(int Id) : IRequest<Unit>;
