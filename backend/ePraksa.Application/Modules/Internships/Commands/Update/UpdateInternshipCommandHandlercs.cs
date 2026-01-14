using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using ePraksa.Domain.Entities.Internships;
using ePraksa.Application.Abstractions;

namespace ePraksa.Application.Modules.Internships.Commands.UpdateInternship
{
    public class UpdateInternshipCommandHandler : IRequestHandler<UpdateInternshipCommand, Unit>
    {
        private readonly IAppDbContext _context;
        private readonly IHttpContextAccessor _http;

        public UpdateInternshipCommandHandler(IAppDbContext context, IHttpContextAccessor http)
        {
            _context = context;
            _http = http;
        }

        public async Task<Unit> Handle(UpdateInternshipCommand request, CancellationToken cancellationToken)
        {
            var user = _http.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException();

            var isAdmin = user.FindFirst("is_admin")?.Value == "true";
            var isCompany = user.FindFirst("is_company")?.Value == "true";

            var entity = await _context.Internships
                .Include(i => i.InternshipTechnologies)
                .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);

            if (entity == null)
                throw new KeyNotFoundException($"Internship with ID {request.Id} not found.");

            int allowedCompanyId;

            if (isAdmin)
            {
                allowedCompanyId = request.CompanyId;
            }
            else if (isCompany)
            {
                var userIdStr = user.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!int.TryParse(userIdStr, out var userId))
                    throw new UnauthorizedAccessException("Missing user id claim.");

                allowedCompanyId = await _context.CompanyProfiles
                    .Where(cp => cp.UserId == userId)
                    .Select(cp => cp.Id) // profile_id
                    .SingleAsync(cancellationToken);

              
                if (entity.CompanyId != allowedCompanyId)
                    throw new UnauthorizedAccessException("Not allowed to edit this internship.");
            }
            else
            {
                throw new UnauthorizedAccessException();
            }

            entity.CompanyId = allowedCompanyId;
            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.DurationMonths = request.DurationMonths;
            entity.Location = request.Location;
            entity.DateEnd = request.DateEnd;
            entity.IsActive = request.IsActive;

            entity.InternshipTechnologies.Clear();

            if (request.TechnologyIds != null && request.TechnologyIds.Any())
            {
                foreach (var techId in request.TechnologyIds)
                {
                    entity.InternshipTechnologies.Add(new InternshipTechnology
                    {
                        InternshipId = entity.Id,
                        TechnologyId = techId
                    });
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
