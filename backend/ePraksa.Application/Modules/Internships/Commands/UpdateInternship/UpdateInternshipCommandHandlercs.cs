using MediatR;
using Microsoft.EntityFrameworkCore;
using ePraksa.Domain.Entities.Internships;
using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;

namespace ePraksa.Application.Modules.Internships.Commands.UpdateInternship
{
    public class UpdateInternshipCommandHandler : IRequestHandler<UpdateInternshipCommand, Unit>
    {
        private readonly IAppDbContext _context;

        public UpdateInternshipCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdateInternshipCommand request, CancellationToken cancellationToken)
        {
            
            var entity = await _context.Internships
                .Include(i => i.InternshipTechnologies)
                .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);

            
            if (entity == null)
            {
                

                throw new KeyNotFoundException($"Internship with ID {request.Id} not found.");
            }

          
            entity.CompanyId = request.CompanyId;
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

            // 5. Save changes
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
