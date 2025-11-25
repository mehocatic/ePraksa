using MediatR;

namespace ePraksa.Application.Modules.Users.Queries.GetById;

public sealed record GetUserByIdQuery(int Id) : IRequest<GetUserByIdQueryDto>;
