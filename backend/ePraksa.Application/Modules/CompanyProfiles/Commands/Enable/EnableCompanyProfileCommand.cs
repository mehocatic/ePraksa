using MediatR;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Enable;

public sealed record EnableCompanyProfileCommand(int Id) : IRequest<Unit>;
