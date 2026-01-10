using ePraksa.Application.Internships.DTOs;

namespace ePraksa.Application.Modules.FavoriteInternships.Dtos
{
    public class FavoriteInternshipDto
    {
        public int InternshipId { get; set; }
        public InternshipDto? Internship { get; set; }
        public DateTime DateAdded { get; set; }
    }
}
