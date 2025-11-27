using ePraksa.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Update;

public sealed class UpdateCompanyProfileCommandHandler
    : IRequestHandler<UpdateCompanyProfileCommand, Unit>
{
    private readonly IAppDbContext _ctx;

    public UpdateCompanyProfileCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<Unit> Handle(UpdateCompanyProfileCommand request, CancellationToken ct)
    {
        var entity = await _ctx.CompanyProfiles
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

        if (entity == null)
            throw new Application.Common.Exceptions.ePraksaNotFoundException("Company profile not found.");

        entity.Name = request.Name;
        entity.Description = request.Description;
        entity.Website = request.Website;
        entity.CityId = request.CityId;

        await _ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
