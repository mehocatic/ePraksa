using MediatR;
using ePraksa.Application.Modules.CompanyProfiles.Dtos;

namespace ePraksa.Application.Modules.CompanyProfiles.Queries.GetAll;

public sealed record GetAllCompanyProfilesQuery : IRequest<List<CompanyProfileDto>>;
