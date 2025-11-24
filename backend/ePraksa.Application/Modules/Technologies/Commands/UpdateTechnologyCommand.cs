using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Application.Modules.Technologies.Commands
{
    public sealed record UpdateTechnologyCommand(int Id, string Name)
     : IRequest;

}
