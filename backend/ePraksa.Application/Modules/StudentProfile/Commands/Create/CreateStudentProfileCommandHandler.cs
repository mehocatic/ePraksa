using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.StudentProfile.Dtos;
using ePraksa.Domain.Entities.Students;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.StudentProfile.Commands.Create;

public sealed class CreateStudentProfileCommandHandler
    : IRequestHandler<CreateStudentProfileCommand, StudentProfileDto>
{
    private readonly IAppDbContext _ctx;

    public CreateStudentProfileCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<StudentProfileDto> Handle(CreateStudentProfileCommand request, CancellationToken ct)
    {
        // Provjeravamo da li korisnik vec ima profil (UserId mora biti jedinstven u tabeli profila)
        var exists = await _ctx.StudentProfiles
            .AnyAsync(x => x.UserId == request.UserId, ct);

        if (exists)
            throw new ePraksaConflictException(
                "Student profile already exists for this user.");

        var entity = new StudentProfile
        {
            UserId = request.UserId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            BirthDate = request.BirthDate,
            Faculty = request.Faculty,
            CityId = request.CityId
        };

        _ctx.StudentProfiles.Add(entity);
        await _ctx.SaveChangesAsync(ct);

        return new StudentProfileDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            BirthDate = entity.BirthDate,
            Faculty = entity.Faculty,
            CityId = entity.CityId
        };
    }
}
