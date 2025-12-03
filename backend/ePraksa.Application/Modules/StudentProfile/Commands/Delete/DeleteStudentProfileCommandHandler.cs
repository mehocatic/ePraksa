using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.StudentProfile.Commands.Delete;

public sealed class DeleteStudentProfileCommandHandler
    : IRequestHandler<DeleteStudentProfileCommand, Unit>
{
    private readonly IAppDbContext _ctx;

    public DeleteStudentProfileCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<Unit> Handle(DeleteStudentProfileCommand request, CancellationToken ct)
    {
        var entity = await _ctx.StudentProfiles
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

        if (entity == null)
            throw new ePraksaNotFoundException("Student profile not found.");

        entity.IsDeleted = true;
        entity.ModifiedAtUtc = DateTime.UtcNow;

        await _ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
