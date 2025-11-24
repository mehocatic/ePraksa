using ePraksa.Application.Modules.Technologies.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Application.Modules.Technologies.Queries
{
    public sealed record GetAllTechnologiesQuery()
    : IRequest<List<TechnologyDto>>;

}
