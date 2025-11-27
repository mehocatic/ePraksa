using ePraksa.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Disable;

public sealed class DisableCompanyProfileCommandHandler
    : IRequestHandler<DisableCompanyProfileCommand, Unit>
{
    private readonly IAppDbContext _ctx;

    public DisableCompanyProfileCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<Unit> Handle(DisableCompanyProfileCommand request, CancellationToken ct)
    {
        var entity = await _ctx.CompanyProfiles
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

        if (entity == null)
            throw new Application.Common.Exceptions.ePraksaNotFoundException("Company profile not found.");

        entity.IsDeleted = true;

        await _ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
