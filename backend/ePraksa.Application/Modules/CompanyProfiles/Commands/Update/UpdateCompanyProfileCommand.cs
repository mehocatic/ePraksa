using MediatR;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Update;

public sealed record UpdateCompanyProfileCommand(
    int Id,
    string Name,
    string? Description,
    string? Website,
    int? CityId
) : IRequest<Unit>;
