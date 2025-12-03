using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Internships.Commands.Delete;

public sealed class DeleteInternshipCommandHandler
    : IRequestHandler<DeleteInternshipCommand, Unit>
{
    private readonly IAppDbContext _ctx;

    public DeleteInternshipCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<Unit> Handle(DeleteInternshipCommand request, CancellationToken ct)
    {
        var entity = await _ctx.Internships
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

        if (entity == null)
            throw new ePraksaNotFoundException("Internship not found.");

        entity.IsDeleted = true;
        entity.ModifiedAtUtc = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
