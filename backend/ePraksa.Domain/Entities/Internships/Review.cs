using ePraksa.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Domain.Entities.Internships
{
    public class Review : BaseEntity
    {
        public int StudentInternshipId { get; set; }
        public StudentInternship StudentInternship { get; set; }

        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime Date { get; set; }
    }
}