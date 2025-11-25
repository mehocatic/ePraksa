using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using ePraksa.Application.Modules.Users.Dtos;
using ePraksa.Domain.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using IdentityUser = ePraksa.Domain.Entities.Identity.User;

namespace ePraksa.Application.Modules.Users.Commands;

public sealed record CreateUserCommand(
    string Email,
    string Password,
    string UserType
) : IRequest<UserDto>;


public sealed class CreateUserCommandHandler
    : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IAppDbContext _ctx;
    private readonly IPasswordHasher<IdentityUser> _hasher;

    public CreateUserCommandHandler(
        IAppDbContext ctx,
        IPasswordHasher<IdentityUser> hasher)
    {
        _ctx = ctx;
        _hasher = hasher;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken ct)
    {
        // ----------- EMAIL CHECK -------------
        var exists = await _ctx.Users
            .AnyAsync(x => x.Email.ToLower() == request.Email.ToLower(), ct);

        if (exists)
            throw new ePraksaConflictException("User with this email already exists.");

        var entity = new IdentityUser
        {
            Email = request.Email.Trim(),
            PasswordHash = _hasher.HashPassword(null!, request.Password),
            UserType = request.UserType.Trim(),
            IsEnabled = true,
            RegistrationDate = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            IsDeleted = false
        };

        _ctx.Users.Add(entity);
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
