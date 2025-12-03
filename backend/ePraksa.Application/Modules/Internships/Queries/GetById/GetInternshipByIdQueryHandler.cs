using MediatR;
using Microsoft.EntityFrameworkCore;
using ePraksa.Application.Abstractions;
using ePraksa.Application.Internships.DTOs;

namespace ePraksa.Application.Internships.Queries.GetInternshipById
{
    public class GetInternshipByIdQueryHandler : IRequestHandler<GetInternshipByIdQuery, InternshipDto?>
    {
        private readonly IAppDbContext _context;

        public GetInternshipByIdQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<InternshipDto?> Handle(GetInternshipByIdQuery request, CancellationToken cancellationToken)
        {

            var entity = await _context.Internships
                .Include(x => x.Company)
                .Include(x => x.InternshipTechnologies)
                .ThenInclude(it => it.Technology)
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);

            if (entity == null)
                throw new ePraksaNotFoundException("Internship not found.");

            var dto = await _context.Internships
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new InternshipDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    DurationMonths = x.DurationMonths,
                    Location = x.Location,
                    DatePosted = x.DatePosted,
                    DateEnd = x.DateEnd,
                    IsActive = x.IsActive,

                    CompanyId = x.CompanyId,
                    CompanyName = x.Company.Name,

                    // Join with technologies
                    TechnologyNames = x.InternshipTechnologies
                        .Select(it => it.Technology.Name)
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            return dto;
        }
    }
}
