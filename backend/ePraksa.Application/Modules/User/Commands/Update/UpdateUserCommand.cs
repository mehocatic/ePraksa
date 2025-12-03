using MediatR;

namespace ePraksa.Application.Modules.Users.Commands.Update;

public sealed record UpdateUserCommand(
    int Id,
    string Email,
    string UserType) : IRequest<Unit>;
