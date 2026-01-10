using ePraksa.Application.Abstractions;
using ePraksa.Application.Internships.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.FavoriteInternships.Queries.GetAll
{
    public class GetAllFavoriteInternshipsQueryHandler : IRequestHandler<GetAllFavoriteInternshipsQuery, List<InternshipDto>>
    {
        private readonly IAppDbContext _context;
        private readonly IAppCurrentUser _currentUser;

        public GetAllFavoriteInternshipsQueryHandler(IAppDbContext context, IAppCurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<List<InternshipDto>> Handle(GetAllFavoriteInternshipsQuery request, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId == null) throw new UnauthorizedAccessException();
            var userId = _currentUser.UserId.Value;

            var query = _context.FavoriteInternships
                .Include(f => f.Internship)
                .ThenInclude(i => i.Company)
                .Include(f => f.Internship)
                .ThenInclude(i => i.InternshipTechnologies)
                .ThenInclude(it => it.Technology)
                .Where(f => f.Profile.UserId == userId)
                .Select(f => f.Internship);

            var dtos = await query.Select(i => new InternshipDto
            {
                Id = i.Id,
                Name = i.Name,
                Description = i.Description,
                DurationMonths = i.DurationMonths,
                Location = i.Location,
                DatePosted = i.DatePosted,
                DateEnd = i.DateEnd,
                IsActive = i.IsActive,
                CompanyId = i.CompanyId,
                CompanyName = i.Company.Name,
                TechnologyNames = i.InternshipTechnologies.Select(t => t.Technology.Name).ToList()
            })
            .ToListAsync(cancellationToken);

            return dtos;
        }
    }
}
