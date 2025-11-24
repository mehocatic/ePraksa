using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.Users.Dtos;
using ePraksa.Domain.Entities.Identity;
using MediatR;
using Microsoft.EntityFrameworkCore;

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

    public CreateUserCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken ct)
    {
        var exists = await _ctx.Users.AnyAsync(x => x.Email == request.Email, ct);

        if (exists)
            throw new ePraksa.Application.Common.Exceptions.ePraksaConflictException(
                "User with this email already exists.");

        var entity = new User
        {
            Email = request.Email,
            PasswordHash = Hash(request.Password), // Implement hash method!
            UserType = request.UserType,
            IsEnabled = true,
            RegistrationDate = DateTime.UtcNow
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

    // You should implement a password hash method for security
    private string Hash(string password)
    {
        // Example only, do not use in production!
        return password; // Replace with real hash!
    }
}
