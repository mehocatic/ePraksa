using ePraksa.Application.Abstractions;
using ePraksa.Domain.Entities.Internships;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Internships.Commands.Disable
{
    public class DisableInternshipCommandHandler : IRequestHandler<DisableInternshipCommand, Unit>
    {
        private readonly IAppDbContext _context;

        public DisableInternshipCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DisableInternshipCommand request, CancellationToken cancellationToken)
        {
            
            var entity = await _context.Internships
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

           
            if (entity == null)
            {
                
                throw new KeyNotFoundException($"Internship with ID {request.Id} not found.");
            }

            if (entity.IsActive)
            {
                entity.IsActive = false;

                // 4. Save changes
                await _context.SaveChangesAsync(cancellationToken);
            }

            return Unit.Value;
        }
    }
}
