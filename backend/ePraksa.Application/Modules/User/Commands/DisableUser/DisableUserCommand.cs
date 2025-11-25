using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Application.Modules.User.Commands.DisableUser
{
    public sealed record DisableUserCommand(int Id) : IRequest;

}
