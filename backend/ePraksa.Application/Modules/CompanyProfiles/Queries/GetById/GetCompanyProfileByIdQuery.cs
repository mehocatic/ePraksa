using MediatR;
using ePraksa.Application.Modules.CompanyProfiles.Dtos;

namespace ePraksa.Application.Modules.CompanyProfiles.Queries.GetById;

public sealed record GetCompanyProfileByIdQuery(int Id) : IRequest<CompanyProfileDto>;
