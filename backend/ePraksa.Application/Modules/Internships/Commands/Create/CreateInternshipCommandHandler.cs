using ePraksa.Application.Abstractions;
using ePraksa.Domain.Entities.Internships;
using MediatR;

namespace ePraksa.Application.Modules.Internships.Commands.Create
{
    public class CreateInternshipCommandHandler : IRequestHandler<CreateInternshipCommand, int>
    {
        private readonly IAppDbContext _context;

        public CreateInternshipCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateInternshipCommand request, CancellationToken cancellationToken)
        {
            var entity = new Internship
            {
                CompanyId = request.CompanyId,
                Name = request.Name,
                Description = request.Description,
                DurationMonths = request.DurationMonths,
                Location = request.Location,
                DateEnd = request.DateEnd,

                IsActive=request.IsActive,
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
