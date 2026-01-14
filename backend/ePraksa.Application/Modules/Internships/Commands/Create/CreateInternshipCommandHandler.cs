using ePraksa.Application.Abstractions;
using ePraksa.Domain.Entities.Internships;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ePraksa.Application.Modules.Internships.Commands.Create
{
    public class CreateInternshipCommandHandler : IRequestHandler<CreateInternshipCommand, int>
    {
        private readonly IAppDbContext _context;
        private readonly IHttpContextAccessor _http;

        public CreateInternshipCommandHandler(IAppDbContext context, IHttpContextAccessor http)
        {
            _context = context;
            _http = http;
        }

        public async Task<int> Handle(CreateInternshipCommand request, CancellationToken cancellationToken)
        {
            var user = _http.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException();

            var isAdmin = user.FindFirst("is_admin")?.Value == "true";
            var isCompany = user.FindFirst("is_company")?.Value == "true";

            int companyId;

            if (isAdmin)
            {
            
                companyId = request.CompanyId;
            }
            else if (isCompany)
            {
             
                var userIdStr = user.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!int.TryParse(userIdStr, out var userId))
                    throw new UnauthorizedAccessException("Missing user id claim.");

                companyId = await _context.CompanyProfiles
                    .Where(cp => cp.UserId == userId)
                    .Select(cp => cp.Id)
                    .SingleAsync(cancellationToken);
            }
            else
            {
                throw new UnauthorizedAccessException();
            }

            var entity = new Internship
            {
                CompanyId = companyId,
                Name = request.Name,
                Description = request.Description,
                DurationMonths = request.DurationMonths,
                Location = request.Location,
                DateEnd = request.DateEnd,
                IsActive = request.IsActive,
                DatePosted = DateTime.UtcNow,
            };

            if (request.TechnologyIds != null && request.TechnologyIds.Any())
            {
                foreach (var techId in request.TechnologyIds)
                {
                    entity.InternshipTechnologies.Add(new InternshipTechnology
                    {
                        TechnologyId = techId
                    });
                }
            }

            _context.Internships.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }
}
