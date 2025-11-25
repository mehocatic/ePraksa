namespace ePraksa.Application.Modules.Users.Queries.GetById;

public sealed class GetUserByIdQueryDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public DateTime RegistrationDate { get; set; }
}
