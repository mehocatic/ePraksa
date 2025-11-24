using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.Technologies.Dtos;
using ePraksa.Domain.Entities.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Technologies.Commands;

public sealed record CreateTechnologyCommand(string Name) : IRequest<TechnologyDto>;

public sealed class CreateTechnologyCommandHandler
    : IRequestHandler<CreateTechnologyCommand, TechnologyDto>
{
    private readonly IAppDbContext _ctx;

    public CreateTechnologyCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<TechnologyDto> Handle(CreateTechnologyCommand request, CancellationToken ct)
    {
        var exists = await _ctx.Technologies
            .AnyAsync(x => x.Name == request.Name, ct);

        if (exists)
            throw new ePraksa.Application.Common.Exceptions.ePraksaConflictException(
                "Technology already exists.");

        var entity = new Technology
        {
            Name = request.Name
        };

        _ctx.Technologies.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        return new TechnologyDto
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }
}
