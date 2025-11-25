
using ePraksa.Application.Modules.Users.Queries.GetAll;

namespace ePraksa.Application.Modules.Users.Queries.GetAll;

public sealed class getlAllUsersQueryDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
}
