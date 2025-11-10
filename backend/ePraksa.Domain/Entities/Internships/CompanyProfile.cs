using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Identity;
using ePraksa.Domain.Entities.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Domain.Entities.Companies
{
    public class CompanyProfile : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Website { get; set; }

        public int? CityId { get; set; }
        public City? City { get; set; }

      //  public ICollection<Internship> Internships { get; set; } = new List<Internship>();
    }
}