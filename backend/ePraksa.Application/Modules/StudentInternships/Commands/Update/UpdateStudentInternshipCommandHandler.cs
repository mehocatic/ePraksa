using ePraksa.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.StudentInternships.Commands.Update
{
    public class UpdateStudentInternshipCommandHandler : IRequestHandler<UpdateStudentInternshipCommand, Unit>
    {
        private readonly IAppDbContext _context;
        private readonly IAppCurrentUser _currentUser;

        public UpdateStudentInternshipCommandHandler(IAppDbContext context, IAppCurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Unit> Handle(UpdateStudentInternshipCommand request, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId == null) throw new UnauthorizedAccessException();
            var userId = _currentUser.UserId.Value;

            var studentProfile = await _context.StudentProfiles
                .FirstOrDefaultAsync(sp => sp.UserId == userId, cancellationToken);

            if (studentProfile == null)
            {
                throw new KeyNotFoundException("Student profile not found.");
            }

            var entity = await _context.StudentInternships
                .FirstOrDefaultAsync(si => si.Id == request.Id, cancellationToken);

            if (entity == null)
            {
                throw new KeyNotFoundException($"Application with ID {request.Id} not found.");
            }

            if (entity.ProfileId != studentProfile.Id)
            {
                throw new UnauthorizedAccessException("You are not authorized to update this application.");
            }

            if (entity.StatusId != 1) // 1 = Pending
            {
                throw new InvalidOperationException("Only pending applications can be updated.");
            }

            entity.MotivationLetter = request.MotivationLetter;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
