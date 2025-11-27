using MediatR;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Disable;

public sealed record DisableCompanyProfileCommand(int Id) : IRequest<Unit>;
