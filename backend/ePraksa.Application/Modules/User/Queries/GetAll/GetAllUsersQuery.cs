using MediatR;

namespace ePraksa.Application.Modules.Users.Queries.GetAll;

public sealed record GetAllUsersQuery : IRequest<List<getlAllUsersQueryDto>>;
