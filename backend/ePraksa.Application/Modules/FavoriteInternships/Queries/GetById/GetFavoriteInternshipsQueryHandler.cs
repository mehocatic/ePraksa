using ePraksa.Application.Abstractions;
using ePraksa.Application.Internships.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.FavoriteInternships.Queries.GetById
{
    public class GetFavoriteInternshipByIdQueryHandler : IRequestHandler<GetFavoriteInternshipByIdQuery, InternshipDto>
    {
        private readonly IAppDbContext _context;
        private readonly IAppCurrentUser _currentUser;

        public GetFavoriteInternshipByIdQueryHandler(IAppDbContext context, IAppCurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<InternshipDto> Handle(GetFavoriteInternshipByIdQuery request, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId == null) throw new UnauthorizedAccessException();
            var userId = _currentUser.UserId.Value;

            var favorite = await _context.FavoriteInternships
                .Include(f => f.Internship)
                .ThenInclude(i => i.Company)
                .Include(f => f.Internship)
                .ThenInclude(i => i.InternshipTechnologies)
                .ThenInclude(it => it.Technology)
                .Where(f => f.Profile.UserId == userId && f.InternshipId == request.InternshipId)
                .Select(f => f.Internship)
                .FirstOrDefaultAsync(cancellationToken);

            if (favorite == null)
            {
                throw new KeyNotFoundException($"Favorite internship with ID {request.InternshipId} not found.");
            }

            return new InternshipDto
            {
                Id = favorite.Id,
                Name = favorite.Name,
                Description = favorite.Description,
                DurationMonths = favorite.DurationMonths,
                Location = favorite.Location,
                DatePosted = favorite.DatePosted,
                DateEnd = favorite.DateEnd,
                IsActive = favorite.IsActive,
                CompanyId = favorite.CompanyId,
                CompanyName = favorite.Company.Name,
                TechnologyNames = favorite.InternshipTechnologies.Select(t => t.Technology.Name).ToList()
            };
        }
    }
}
