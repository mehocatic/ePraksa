using MediatR;

namespace ePraksa.Application.Modules.Internships.Commands.Delete;

public sealed record DeleteInternshipCommand(int Id) : IRequest<Unit>;
