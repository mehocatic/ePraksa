using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Technologies.Commands.Update;

public sealed class UpdateTechnologyCommandHandler
    : IRequestHandler<UpdateTechnologyCommand, Unit>
{
    private readonly IAppDbContext _ctx;

    public UpdateTechnologyCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<Unit> Handle(UpdateTechnologyCommand request, CancellationToken ct)
    {
        // 1. Find the entity to update
        var entity = await _ctx.Technologies
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new ePraksaNotFoundException("Technology not found.");

        // 2. Check for name duplicates (excluding the current entity)
        var duplicateExists = await _ctx.Technologies
            .AnyAsync(x => x.Name == request.Name && x.Id != request.Id, ct);

        if (duplicateExists)
            throw new ePraksaConflictException("Another technology with this name already exists.");

        // 3. Update properties
        entity.Name = request.Name;

        // 4. Save changes
        await _ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
