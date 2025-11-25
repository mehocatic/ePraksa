using ePraksa.Application.Abstractions;
using ePraksa.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace ePraksa.Application.Modules.Users.Queries.GetById;

public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, GetUserByIdQueryDto>
{
    private readonly IAppDbContext _ctx;

    public GetUserByIdQueryHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<GetUserByIdQueryDto> Handle(GetUserByIdQuery request, CancellationToken ct)
    {
        var entity = await _ctx.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new ePraksaNotFoundException("User not found.");

        return new GetUserByIdQueryDto
        {
            Id = entity.Id,
            Email = entity.Email,
            UserType = entity.UserType,
            IsEnabled = entity.IsEnabled,
            RegistrationDate = entity.RegistrationDate
        };
    }
}
