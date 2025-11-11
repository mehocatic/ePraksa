using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Domain.Entities.Internships
{
    public class FavoriteInternship : BaseEntity
    {
        public int ProfileId { get; set; }
        public StudentProfile Profile { get; set; }

        public int InternshipId { get; set; }
        public Internship Internship { get; set; }

        public DateTime DateAdded { get; set; }
    }
}