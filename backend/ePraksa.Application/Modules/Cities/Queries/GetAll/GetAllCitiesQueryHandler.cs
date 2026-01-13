using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.Cities.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Cities.Queries.GetAll;

public sealed class GetAllCitiesQueryHandler : IRequestHandler<GetAllCitiesQuery, List<CityDto>>
{
    private readonly IAppDbContext _ctx;

    public GetAllCitiesQueryHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<List<CityDto>> Handle(GetAllCitiesQuery request, CancellationToken ct)
    {
        var cities = await _ctx.Cities
            .OrderBy(c => c.Name)
            .Select(c => new CityDto
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync(ct);

        return cities;
    }
}
