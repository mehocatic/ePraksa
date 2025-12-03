using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.Technologies.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Technologies.Queries.GetAll;

public sealed class GetAllTechnologiesQueryHandler
    : IRequestHandler<GetAllTechnologiesQuery, List<TechnologyDto>>
{
    private readonly IAppDbContext _ctx;

    public GetAllTechnologiesQueryHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<List<TechnologyDto>> Handle(GetAllTechnologiesQuery request, CancellationToken ct)
    {
        return await _ctx.Technologies
             .Where(x => !x.IsDeleted)
             .AsNoTracking()
             .Select(x => new TechnologyDto
             {
                 Id = x.Id,
                 Name = x.Name
             })
             .ToListAsync(ct);

    }
}

