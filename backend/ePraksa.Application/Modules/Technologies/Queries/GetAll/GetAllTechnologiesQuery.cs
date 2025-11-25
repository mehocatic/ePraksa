using ePraksa.Application.Modules.Technologies.Dtos;
using MediatR;

namespace ePraksa.Application.Modules.Technologies.Queries.GetAll;

public sealed record GetAllTechnologiesQuery : IRequest<List<TechnologyDto>>;
