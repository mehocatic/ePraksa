using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.CompanyProfiles.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.CompanyProfiles.Queries.GetAll;

public sealed class GetAllCompanyProfilesQueryHandler
    : IRequestHandler<GetAllCompanyProfilesQuery, List<CompanyProfileDto>>
{
    private readonly IAppDbContext _ctx;

    public GetAllCompanyProfilesQueryHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<List<CompanyProfileDto>> Handle(GetAllCompanyProfilesQuery request, CancellationToken ct)
    {
        return await _ctx.CompanyProfiles
            .Where(x => !x.IsDeleted)
            .Include(x => x.User)
            .Include(x => x.City)
            .AsNoTracking()
            .Select(x => new CompanyProfileDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Website = x.Website,
                CityId = x.CityId,
                CityName = x.City != null ? x.City.Name : null,
                UserId = x.UserId,
                UserEmail = x.User.Email
            })
            .ToListAsync(ct);

    }

}
