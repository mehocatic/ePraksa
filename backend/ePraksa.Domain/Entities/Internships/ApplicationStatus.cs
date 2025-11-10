using ePraksa.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Domain.Entities.Internships
{
    public class ApplicationStatus : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        //public ICollection<StudentInternship> Applications { get; set; } = new List<StudentInternship>();
    }
}
