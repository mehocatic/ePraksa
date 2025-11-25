namespace ePraksa.Application.Modules.Users.Queries.GetAll;

public sealed class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<getlAllUsersQueryDto>>
{
    private readonly IAppDbContext _ctx;

    public GetAllUsersQueryHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<List<getlAllUsersQueryDto>> Handle(GetAllUsersQuery request, CancellationToken ct)
    {
        return await _ctx.Users
            .AsNoTracking()
            .OrderByDescending(x => x.RegistrationDate) // Sortiramo po datumu registracije (najnoviji prvi)
            .Select(x => new getlAllUsersQueryDto
            {
                Id = x.Id,
                Email = x.Email,
                UserType = x.UserType,
                IsEnabled = x.IsEnabled
            })
            .ToListAsync(ct);
    }
}
