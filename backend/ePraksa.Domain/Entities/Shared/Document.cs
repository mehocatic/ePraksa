using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Domain.Entities.Shared
{
    public class Document : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public DateTime UploadDate { get; set; }

        public int ProfileId { get; set; }
        public StudentProfile Profile { get; set; }
    }
}
