using ePraksa.Application.Modules.Technologies.Dtos;
using MediatR;

namespace ePraksa.Application.Modules.Technologies.Commands.Create;

public sealed record CreateTechnologyCommand(string Name) : IRequest<TechnologyDto>;
