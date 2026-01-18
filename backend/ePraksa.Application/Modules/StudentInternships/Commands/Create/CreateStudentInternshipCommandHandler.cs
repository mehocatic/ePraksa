using ePraksa.Application.Abstractions;
using ePraksa.Domain.Entities.Internships;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.StudentInternships.Commands.Create
{
    public class CreateStudentInternshipCommandHandler : IRequestHandler<CreateStudentInternshipCommand, int>
    {
        private readonly IAppDbContext _context;
        private readonly IAppCurrentUser _currentUser;

        public CreateStudentInternshipCommandHandler(IAppDbContext context, IAppCurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<int> Handle(CreateStudentInternshipCommand request, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId == null) throw new UnauthorizedAccessException();
            var userId = _currentUser.UserId.Value;

            var studentProfile = await _context.StudentProfiles
                .FirstOrDefaultAsync(sp => sp.UserId == userId, cancellationToken);

            if (studentProfile == null)
            {
                throw new KeyNotFoundException("Student profile not found for current user.");
            }

            var internshipExists = await _context.Internships
                .AnyAsync(i => i.Id == request.InternshipId, cancellationToken);

            if (!internshipExists)
            {
                throw new KeyNotFoundException($"Internship with ID {request.InternshipId} not found.");
            }

            var existingApplication = await _context.StudentInternships
                .FirstOrDefaultAsync(si => si.ProfileId == studentProfile.Id && si.InternshipId == request.InternshipId, cancellationToken);

            if (existingApplication != null)
            {
                throw new InvalidOperationException("You have already applied to this internship.");
            }

            var entity = new StudentInternship
            {
                ProfileId = studentProfile.Id,
                InternshipId = request.InternshipId,
                ApplicationDate = DateTime.UtcNow,
                MotivationLetter = request.MotivationLetter,
                StatusId = 1 // Pending status
            };

            _context.StudentInternships.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
