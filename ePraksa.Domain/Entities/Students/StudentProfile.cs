using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Identity;
using ePraksa.Domain.Entities.Shared;

namespace ePraksa.Domain.Entities.Students
{
    public class StudentProfile : BaseEntity
    {
        public int UserId { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public DateTime? BirthDate { get; set; }
        public string? Faculty { get; set; }
        public int? CityId { get; set; }

        // Navigation properties
        public User? User { get; set; }
        public City? City { get; set; }
    }
}
