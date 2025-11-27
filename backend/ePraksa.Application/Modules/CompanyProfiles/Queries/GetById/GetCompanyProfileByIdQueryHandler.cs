using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.CompanyProfiles.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.CompanyProfiles.Queries.GetById;

public sealed class GetCompanyProfileByIdQueryHandler
    : IRequestHandler<GetCompanyProfileByIdQuery, CompanyProfileDto>
{
    private readonly IAppDbContext _ctx;

    public GetCompanyProfileByIdQueryHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<CompanyProfileDto> Handle(GetCompanyProfileByIdQuery request, CancellationToken ct)
    {
        var entity = await _ctx.CompanyProfiles
            .Include(x => x.User)
            .Include(x => x.City)
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

        if (entity == null)
            throw new Application.Common.Exceptions.ePraksaNotFoundException("Company profile not found.");

        return new CompanyProfileDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Website = entity.Website,
            CityId = entity.CityId,
            CityName = entity.City?.Name,
            UserId = entity.UserId,
            UserEmail = entity.User.Email
        };
    }
}
