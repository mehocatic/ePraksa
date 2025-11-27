using ePraksa.Application.Modules.CompanyProfiles.Dtos;
using MediatR;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Create;

public sealed record CreateCompanyProfileCommand(
    int UserId,
    string Name,
    string? Description,
    string? Website,
    int? CityId
) : IRequest<CompanyProfileDto>;
