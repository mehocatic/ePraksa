using ePraksa.Application.Modules.Technologies.Dtos;
using MediatR;

namespace ePraksa.Application.Modules.Technologies.Queries.GetById;

public sealed record GetTechnologyByIdQuery(int Id) : IRequest<TechnologyDto>;
