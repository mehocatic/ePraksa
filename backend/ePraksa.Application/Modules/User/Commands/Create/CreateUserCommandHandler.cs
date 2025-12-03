using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using ePraksa.Application.Modules.Users.Commands.CreateUser;
using ePraksa.Domain.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using IdentityUser = ePraksa.Domain.Entities.Identity.User; 

namespace ePraksa.Application.Modules.Users.Commands.Create;

public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, CreateUserCommandDto>
{
    private readonly IAppDbContext _ctx;
    private readonly IPasswordHasher<IdentityUser> _hasher;

    public CreateUserCommandHandler(IAppDbContext ctx, IPasswordHasher<IdentityUser> hasher)
    {
        _ctx = ctx;
        _hasher = hasher;
    }

    public async Task<CreateUserCommandDto> Handle(CreateUserCommand request, CancellationToken ct)
    {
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
            // BaseEntity properties ako ih imaš (npr. CreatedAt)
        };

        _ctx.Users.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        return new CreateUserCommandDto
        {
            Id = entity.Id,
            Email = entity.Email,
            UserType = entity.UserType
        };
    }
}
