using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Students;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Domain.Entities.Internships
{
    public class StudentInternship : BaseEntity
    {
        public int ProfileId { get; set; }
        public StudentProfile Profile { get; set; }

        public int InternshipId { get; set; }
        public Internship Internship { get; set; }

        public DateTime ApplicationDate { get; set; }
        public int? StatusId { get; set; }
        public ApplicationStatus? Status { get; set; }

        public string? MotivationLetter { get; set; }
        [InverseProperty("StudentInternship")]
        public Review? Review { get; set; }
    }
}