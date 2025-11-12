using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Internships;

namespace ePraksa.Domain.Entities.Shared
{
    public class Technology : BaseEntity
    {
        public string Name { get; set; } = default!;

        public ICollection<InternshipTechnology> InternshipTechnologies { get; set; } = new List<InternshipTechnology>();

    }
}
