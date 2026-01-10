using ePraksa.Application.Abstractions;
using ePraksa.Domain.Entities.Internships;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.FavoriteInternships.Commands.Create
{
    public class CreateFavoriteInternshipCommandHandler : IRequestHandler<CreateFavoriteInternshipCommand, int>
    {
        private readonly IAppDbContext _context;
        private readonly IAppCurrentUser _currentUser;

        public CreateFavoriteInternshipCommandHandler(IAppDbContext context, IAppCurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<int> Handle(CreateFavoriteInternshipCommand request, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId == null) throw new UnauthorizedAccessException();
            var userId = _currentUser.UserId.Value;

            // Find Student Profile for the current user
            // Assuming 1:1 relation Users -> StudentProfiles usually via UserId
            // But FavoriteInternship uses ProfileId

            var studentProfile = await _context.StudentProfiles
                .FirstOrDefaultAsync(sp => sp.UserId == userId, cancellationToken);

            if (studentProfile == null)
            {
                throw new KeyNotFoundException("Student profile not found for current user.");
            }

            // Check if internship exists
            var internshipExists = await _context.Internships
                .AnyAsync(i => i.Id == request.InternshipId, cancellationToken);

            if (!internshipExists)
            {
                throw new KeyNotFoundException($"Internship with ID {request.InternshipId} not found.");
            }

            // Check if already favorite
            var existingFavorite = await _context.FavoriteInternships
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(f => f.ProfileId == studentProfile.Id && f.InternshipId == request.InternshipId, cancellationToken);

            if (existingFavorite != null)
            {
                // If it was deleted, restore it
                if (existingFavorite.IsDeleted)
                {
                    existingFavorite.IsDeleted = false;
                    existingFavorite.DateAdded = DateTime.UtcNow;
                    await _context.SaveChangesAsync(cancellationToken);
                }

                return existingFavorite.Id;
            }

            var entity = new FavoriteInternship
            {
                ProfileId = studentProfile.Id,
                InternshipId = request.InternshipId,
                DateAdded = DateTime.UtcNow
            };


            _context.FavoriteInternships.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
