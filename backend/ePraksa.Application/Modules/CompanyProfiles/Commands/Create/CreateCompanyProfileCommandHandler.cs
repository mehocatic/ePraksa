using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.CompanyProfiles.Dtos;
using ePraksa.Domain.Entities.Companies;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Create;

public sealed class CreateCompanyProfileCommandHandler
    : IRequestHandler<CreateCompanyProfileCommand, CompanyProfileDto>
{
    private readonly IAppDbContext _ctx;

    public CreateCompanyProfileCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<CompanyProfileDto> Handle(CreateCompanyProfileCommand request, CancellationToken ct)
    {
        var exists = await _ctx.CompanyProfiles
            .AnyAsync(x => x.UserId == request.UserId && !x.IsDeleted, ct);

        if (exists)
            throw new Application.Common.Exceptions.ePraksaConflictException("User already has a company profile.");

        var entity = new CompanyProfile
        {
            UserId = request.UserId,
            Name = request.Name,
            Description = request.Description,
            Website = request.Website,
            CityId = request.CityId
        };

        _ctx.CompanyProfiles.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        var dto = await _ctx.CompanyProfiles
            .Where(x => x.Id == entity.Id)
            .Include(x => x.User)
            .Include(x => x.City)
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
            .FirstAsync(ct);

        return dto;
    }
}
