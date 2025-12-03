using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Delete;

public sealed class DeleteCompanyProfileCommandHandler
    : IRequestHandler<DeleteCompanyProfileCommand, Unit>
{
    private readonly IAppDbContext _ctx;

    public DeleteCompanyProfileCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<Unit> Handle(DeleteCompanyProfileCommand request, CancellationToken ct)
    {
        // Load non-deleted entity
        var entity = await _ctx.CompanyProfiles
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

        if (entity == null)
            throw new ePraksaNotFoundException("Company profile not found.");

        // Mark as soft-deleted
        entity.IsDeleted = true;
        entity.ModifiedAtUtc = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
