using ePraksa.Application.Modules.Users.Commands;
namespace ePraksa.Application.Modules.Users.Commands.CreateUser;

public sealed class CreateUserCommandDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
}

