using MediatR;
using Microsoft.EntityFrameworkCore;
using ePraksa.Application.Abstractions;
using ePraksa.Application.Internships.DTOs;

namespace ePraksa.Application.Internships.Queries.GetAll
{
    public class GetInternshipsQueryHandler : IRequestHandler<GetAllInternshipsQuery, List<InternshipDto>>
    {
        private readonly IAppDbContext _context;

        public GetInternshipsQueryHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<List<InternshipDto>> Handle(GetAllInternshipsQuery request, CancellationToken cancellationToken)
        {

            var query = _context.Internships
            .Where(x => !x.IsDeleted) // soft delete filter
            .Include(x => x.Company)
            .Include(x => x.InternshipTechnologies)
                .ThenInclude(it => it.Technology)
            .AsNoTracking()
            .AsQueryable();

            if (request.OnlyActive)
            {
                query = query.Where(x => x.IsActive);
            }



            if (request.CompanyId.HasValue)
            {
                query = query.Where(x => x.CompanyId == request.CompanyId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.ToLower();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(term) ||
                    (x.Description != null && x.Description.ToLower().Contains(term)) ||
                    (x.Location != null && x.Location.ToLower().Contains(term))
                );
            }
            if (!string.IsNullOrWhiteSpace(request.Location))
            {
                query = query.Where(x => x.Location.ToLower().Contains(request.Location.ToLower()));
            }
            if (request.DurationMin.HasValue)
            {
                query = query.Where(x => x.DurationMonths >= request.DurationMin.Value);
            }


            var dtos = await query
                .OrderByDescending(x => x.DatePosted) // Show newest first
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

                    // Extract technology names from the many-to-many relation
                    TechnologyNames = x.InternshipTechnologies
                        .Select(it => it.Technology.Name) 
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            return dtos;
        }
    }
}
