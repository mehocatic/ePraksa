using MediatR;
using Microsoft.EntityFrameworkCore;
using ePraksa.Application.Abstractions;
using ePraksa.Application.Common;
using ePraksa.Application.Internships.DTOs;


namespace ePraksa.Application.Internships.Queries.GetAll
{
    public class GetAllInternshipsQueryHandler : IRequestHandler<GetAllInternshipsQuery, PageResult<InternshipDto>>
    {
        private readonly IAppDbContext _context;
       
        private readonly IAppCurrentUser _currentUser;

        public GetAllInternshipsQueryHandler(IAppDbContext context, IAppCurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }


        public async Task<PageResult<InternshipDto>> Handle(GetAllInternshipsQuery request, CancellationToken cancellationToken)
        {
            if (_currentUser.IsCompany && !_currentUser.IsAdmin)
            {
                var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();

                var companyId = await _context.CompanyProfiles
                    .Where(c => c.UserId == userId)
                    .Select(c => c.Id)
                    .SingleAsync(cancellationToken);

                request.CompanyId = companyId;
            }

            var query = _context.Internships
                .Include(x => x.Company)
                .AsNoTracking()
                .Where(x => !x.IsDeleted);

            // Filtering
            if (request.CompanyId.HasValue)
            {
                query = query.Where(x => x.CompanyId == request.CompanyId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.ToLower();
                query = query.Where(x => x.Name.ToLower().Contains(term) || x.Description.ToLower().Contains(term));
            }

            if (request.OnlyActive)
            {
                query = query.Where(x => x.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(request.Location))
            {
                var loc = request.Location.ToLower();
                query = query.Where(x => x.Location.ToLower().Contains(loc));
            }

            if (request.DurationMin.HasValue)
            {
                query = query.Where(x => x.DurationMonths >= request.DurationMin.Value);
            }

            // Project to DTO
            var projectedQuery = query.Select(x => new InternshipDto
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
                TechnologyNames = x.InternshipTechnologies
                    .Select(it => it.Technology.Name)
                    .ToList()
            });

            // Pagination
            return await PageResult<InternshipDto>.FromQueryableAsync(projectedQuery, request.Paging, cancellationToken);
        }
    }
}
