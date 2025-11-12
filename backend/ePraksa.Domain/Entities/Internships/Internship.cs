using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Companies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Domain.Entities.Internships
{
    public class Internship : BaseEntity
    {
        public int CompanyId { get; set; }
        public CompanyProfile Company { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DurationMonths { get; set; }
        public string? Location { get; set; }
        public DateTime DatePosted { get; set; }
        public DateTime? DateEnd { get; set; }
        public bool IsActive { get; set; }

        public ICollection<InternshipTechnology> InternshipTechnologies { get; set; } = new List<InternshipTechnology>();
        public ICollection<StudentInternship> StudentInternships { get; set; } = new List<StudentInternship>();
        public ICollection<FavoriteInternship> FavoriteInternships { get; set; } = new List<FavoriteInternship>();
    }
}