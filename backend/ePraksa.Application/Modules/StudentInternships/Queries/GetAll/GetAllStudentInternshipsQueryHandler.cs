using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.StudentInternships.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.StudentInternships.Queries.GetAll
{
    public class GetAllStudentInternshipsQueryHandler : IRequestHandler<GetAllStudentInternshipsQuery, List<StudentInternshipDto>>
    {
        private readonly IAppDbContext _context;
        private readonly IAppCurrentUser _currentUser;

        public GetAllStudentInternshipsQueryHandler(IAppDbContext context, IAppCurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<List<StudentInternshipDto>> Handle(GetAllStudentInternshipsQuery request, CancellationToken cancellationToken)
        {
            if (_currentUser.UserId == null) throw new UnauthorizedAccessException();
            var userId = _currentUser.UserId.Value;

            var studentProfile = await _context.StudentProfiles
                .FirstOrDefaultAsync(sp => sp.UserId == userId, cancellationToken);

            if (studentProfile == null)
            {
                return new List<StudentInternshipDto>();
            }

            var applications = await _context.StudentInternships
                .Where(si => si.ProfileId == studentProfile.Id)
                .Include(si => si.Internship)
                    .ThenInclude(i => i.Company)
                .Include(si => si.Status)
                .OrderByDescending(si => si.ApplicationDate)
                .Select(si => new StudentInternshipDto
                {
                    Id = si.Id,
                    InternshipId = si.InternshipId,
                    InternshipName = si.Internship.Name,
                    CompanyName = si.Internship.Company.Name,
                    Location = si.Internship.Location ?? "",
                    DurationMonths = si.Internship.DurationMonths,
                    ApplicationDate = si.ApplicationDate,
                    StatusId = si.StatusId,
                    StatusName = si.Status != null ? si.Status.Name : "Pending",
                    MotivationLetter = si.MotivationLetter
                })
.ToListAsync(cancellationToken);

            return applications;
        }
    }
}
