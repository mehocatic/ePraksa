using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ePraksa.Application.Modules.Users.Dtos;

public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = default!;
    public string UserType { get; set; } = default!;
    public bool IsEnabled { get; set; } = true;
    public DateTime RegistrationDate { get; set; }
}

