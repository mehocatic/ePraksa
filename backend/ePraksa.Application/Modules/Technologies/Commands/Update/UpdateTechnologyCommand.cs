using MediatR;

namespace ePraksa.Application.Modules.Technologies.Commands.Update;

public sealed record UpdateTechnologyCommand(int Id, string Name) : IRequest<Unit>;
