using ePraksa.Application.Abstractions;
using ePraksa.Domain.Entities.Students; 
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.StudentProfile.Commands.Delete;

public sealed class DeleteStudentProfileCommandHandler
    : IRequestHandler<DeleteStudentProfileCommand>
{
    private readonly IAppDbContext _ctx;

    public DeleteStudentProfileCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task Handle(DeleteStudentProfileCommand request, CancellationToken ct)
    {
        var entity = await _ctx.StudentProfiles
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new ePraksaNotFoundException(
                "Student profile not found.");

        _ctx.StudentProfiles.Remove(entity);
        await _ctx.SaveChangesAsync(ct);
    }
}
