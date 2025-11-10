using ePraksa.Domain.Entities.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Domain.Entities.Students
{
    public class StudentTechnology
    {
        public int ProfileId { get; set; }
        public StudentProfile Profile { get; set; }

        public int TechnologyId { get; set; }
        public Technology Technology { get; set; }
    }
}