using MediatR;
using ePraksa.Application.Internships.DTOs;

namespace ePraksa.Application.Internships.Queries.GetById
{
    // Returns InternshipDto or null if not found
    public record GetInternshipByIdQuery(int Id) : IRequest<InternshipDto?>;
}
