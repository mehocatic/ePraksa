using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Users.Commands;

public sealed record DeleteUserCommand(int Id) : IRequest<Unit>;

public sealed class DeleteUserCommandExecutor // umjesto Handler
    : IRequestHandler<DeleteUserCommand, Unit>
{
    private readonly IAppDbContext _ctx;

    public DeleteUserCommandExecutor(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken ct)
    {
        var entity = await _ctx.Users
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new ePraksaNotFoundException("User not found.");

        _ctx.Users.Remove(entity);
        await _ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
