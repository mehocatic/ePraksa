using MediatR;
using Microsoft.EntityFrameworkCore;
using ePraksa.Application.Abstractions;

namespace ePraksa.Application.Modules.Internships.Commands.Enable
{
    public class EnableInternshipCommandHandler : IRequestHandler<EnableInternshipCommand, Unit>
    {
        private readonly IAppDbContext _context;

        public EnableInternshipCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(EnableInternshipCommand request, CancellationToken cancellationToken)
        {
         
            var entity = await _context.Internships
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

          
            if (entity == null)
            {
                
                throw new KeyNotFoundException($"Internship with ID {request.Id} not found.");
            }

           
            if (!entity.IsActive)
            {
                entity.IsActive = true;

                

                await _context.SaveChangesAsync(cancellationToken);
            }

            return Unit.Value;
        }
    }
}
