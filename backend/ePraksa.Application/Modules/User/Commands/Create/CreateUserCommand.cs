using MediatR;
using ePraksa.Application.Modules.User.Commands.CreateUser;
namespace ePraksa.Application.Modules.Users.Commands.CreateUser;

public sealed record CreateUserCommand(
    string Email,
    string Password,
    string UserType
) : IRequest<CreateUserCommandDto>;
