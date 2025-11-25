using MediatR;

namespace ePraksa.Application.Modules.Technologies.Commands.Delete;

public sealed record DeleteTechnologyCommand(int Id) : IRequest<Unit>;
