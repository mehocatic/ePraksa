using ePraksa.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.FavoriteInternships.Commands.Delete
{
    public class DeleteFavoriteInternshipCommandHandler : IRequestHandler<DeleteFavoriteInternshipCommand>
    {
        private readonly IAppDbContext _context;
        private readonly IAppCurrentUser _currentUser;

        public DeleteFavoriteInternshipCommandHandler(IAppDbContext context, IAppCurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task Handle(DeleteFavoriteInternshipCommand request, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId == null) throw new UnauthorizedAccessException();
            var userId = _currentUser.UserId.Value;

            var studentProfile = await _context.StudentProfiles
                .FirstOrDefaultAsync(sp => sp.UserId == userId, cancellationToken);

            if (studentProfile == null)
            {
                // If no profile, can't have favorites. Just return or throw. 
                // Return safely to be idempotent? Or throw? consistency says throwIfNotFound usually.
                throw new KeyNotFoundException("Student profile not found.");
            }

            var favorite = await _context.FavoriteInternships
                .FirstOrDefaultAsync(f => f.ProfileId == studentProfile.Id && f.InternshipId == request.InternshipId, cancellationToken);

            if (favorite != null)
            {
                _context.FavoriteInternships.Remove(favorite);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
