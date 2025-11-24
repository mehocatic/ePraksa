using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.Users.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.Users.Queries;

public sealed record GetAllUsersQuery : IRequest<List<UserDto>>;

public sealed class GetAllUsersQueryHandler
    : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    private readonly IAppDbContext _ctx;

    public GetAllUsersQueryHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken ct)
    {
        return await _ctx.Users
            .AsNoTracking()
            .OrderBy(x => x.Email)
            .Select(x => new UserDto
            {
                Id = x.Id,
                Email = x.Email,
                UserType = x.UserType,
                IsEnabled = x.IsEnabled,
                RegistrationDate = x.RegistrationDate
            })
            .ToListAsync(ct);
    }
}
