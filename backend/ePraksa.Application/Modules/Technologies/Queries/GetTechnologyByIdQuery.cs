using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using ePraksa.Application.Modules.Technologies.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Technologies.Queries;

public sealed record GetTechnologyByIdQuery(int Id) : IRequest<TechnologyDto>;

public sealed class GetTechnologyByIdQueryHandler
    : IRequestHandler<GetTechnologyByIdQuery, TechnologyDto>
{
    private readonly IAppDbContext _ctx;

    public GetTechnologyByIdQueryHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<TechnologyDto> Handle(GetTechnologyByIdQuery request, CancellationToken ct)
    {
        var entity = await _ctx.Technologies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new ePraksaNotFoundException("Technology not found.");

        return new TechnologyDto
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }
}
