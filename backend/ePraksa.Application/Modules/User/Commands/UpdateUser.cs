using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.Users.Dtos;
using ePraksa.Domain.Entities.Identity;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Users.Commands;

public sealed record UpdateUserCommand(
    int Id,
    string Email,
    string UserType,
    bool IsEnabled
) : IRequest<UserDto>;

public sealed class UpdateUserCommandHandler
    : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IAppDbContext _ctx;

    public UpdateUserCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        var entity = await _ctx.Users
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new ePraksa.Application.Common.Exceptions.ePraksaNotFoundException(
                $"User with Id {request.Id} not found.");

        entity.Email = request.Email;
        entity.UserType = request.UserType;
        entity.IsEnabled = request.IsEnabled;

        await _ctx.SaveChangesAsync(ct);

        return new UserDto
        {
            Id = entity.Id,
            Email = entity.Email,
            UserType = entity.UserType,
            IsEnabled = entity.IsEnabled,
            RegistrationDate = entity.RegistrationDate
        };
    }
}
