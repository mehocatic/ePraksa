using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Users.Commands.Update;

public sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Unit>
{
    private readonly IAppDbContext _ctx;

    public UpdateUserCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        
        var entity = await _ctx.Users
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new ePraksaNotFoundException("User not found.");

        
        if (!string.Equals(entity.Email, request.Email, StringComparison.OrdinalIgnoreCase))
        {
            var emailTaken = await _ctx.Users
                .AnyAsync(x => x.Email.ToLower() == request.Email.ToLower() && x.Id != request.Id, ct);

            if (emailTaken)
                throw new ePraksaConflictException("Email is already in use by another user.");

            entity.Email = request.Email.Trim();
        }

        entity.UserType = request.UserType.Trim();

        
        await _ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
