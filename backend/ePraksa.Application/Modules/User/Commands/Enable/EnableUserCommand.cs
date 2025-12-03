using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Application.Modules.User.Commands.EnableUser
{
    public sealed record EnableUserCommand(int Id) : IRequest;

}
