using MediatR;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Delete;

public sealed record DeleteCompanyProfileCommand(int Id) : IRequest<Unit>;
