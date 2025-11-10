using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Domain.Entities.Communication
{
    public class Notification : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; }

        public string Content { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime Date { get; set; }
    }
}
