using ePraksa.Application.Modules.Cities.Dtos;
using MediatR;

namespace ePraksa.Application.Modules.Cities.Queries.GetAll;

public sealed record GetAllCitiesQuery() : IRequest<List<CityDto>>;
