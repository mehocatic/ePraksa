using ePraksa.Domain.Common;

namespace ePraksa.Domain.Entities.Students
{
    public class StudentEducation : BaseEntity
    {
        public int ProfileId { get; set; }
        public string Institution { get; set; } = default!;
        public string? StudyProgram { get; set; }
        public string? StudyLevel { get; set; }
        public int? StartYear { get; set; }
        public int? EndYear { get; set; }

        // Navigation property
        public StudentProfile? Profile { get; set; }
    }
}
