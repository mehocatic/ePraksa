using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace ePraksa.Application.Modules.Technologies.Commands.Delete;

public sealed class DeleteTechnologyCommandHandler : IRequestHandler<DeleteTechnologyCommand, Unit>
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
