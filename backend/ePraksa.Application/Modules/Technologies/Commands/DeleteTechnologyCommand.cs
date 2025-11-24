using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Technologies.Commands;

public sealed record DeleteTechnologyCommand(int Id) : IRequest<Unit>;

public sealed class DeleteTechnologyCommandHandler
    : IRequestHandler<DeleteTechnologyCommand, Unit>
{
    private readonly IAppDbContext _ctx;

    public DeleteTechnologyCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<Unit> Handle(DeleteTechnologyCommand request, CancellationToken ct)
    {
        var entity = await _ctx.Technologies
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new ePraksaNotFoundException("Technology not found.");

        _ctx.Technologies.Remove(entity);
        await _ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
