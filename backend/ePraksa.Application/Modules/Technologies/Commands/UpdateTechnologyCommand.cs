using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using ePraksa.Application.Modules.Technologies.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Technologies.Commands;

public sealed record UpdateTechnologyCommand(int Id, string Name) : IRequest<TechnologyDto>;

public sealed class UpdateTechnologyCommandHandler
    : IRequestHandler<UpdateTechnologyCommand, TechnologyDto>
{
    private readonly IAppDbContext _ctx;

    public UpdateTechnologyCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<TechnologyDto> Handle(UpdateTechnologyCommand request, CancellationToken ct)
    {
        var entity = await _ctx.Technologies
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new ePraksaNotFoundException("Technology not found.");

        entity.Name = request.Name;

        await _ctx.SaveChangesAsync(ct);

        return new TechnologyDto
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }
}
