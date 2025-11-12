using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Domain.Entities.Internships
{
    public class InternshipTechnology : BaseEntity
    {
        public int InternshipId { get; set; }
        public Internship Internship { get; set; }

        public int TechnologyId { get; set; }
        public Technology Technology { get; set; }
        public ICollection<InternshipTechnology> InternshipTechnologies { get; set; } = new List<InternshipTechnology>();

    }
}