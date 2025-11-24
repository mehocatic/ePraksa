using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.Users.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Users.Queries;

public sealed record GetUserByIdQuery(int Id) : IRequest<UserDto>;

public sealed class GetUserByIdQueryHandler
    : IRequestHandler<GetUserByIdQuery, UserDto>
{
    private readonly IAppDbContext _ctx;

    public GetUserByIdQueryHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken ct)
    {
        var user = await _ctx.Users
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new UserDto
            {
                Id = x.Id,
                Email = x.Email,
                UserType = x.UserType,
                IsEnabled = x.IsEnabled,
                RegistrationDate = x.RegistrationDate
            })
            .FirstOrDefaultAsync(ct);

        return user;
    }
}
