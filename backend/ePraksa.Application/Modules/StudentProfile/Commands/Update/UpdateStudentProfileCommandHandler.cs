using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.StudentProfile.Dtos;
using ePraksa.Domain.Entities.Students;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.StudentProfiles.Commands.Update;

public sealed class UpdateStudentProfileCommandHandler
    : IRequestHandler<UpdateStudentProfileCommand, StudentProfileDto>
{
    private readonly IAppDbContext _ctx;

    public UpdateStudentProfileCommandHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<StudentProfileDto> Handle(UpdateStudentProfileCommand request, CancellationToken ct)
    {
        var entity = await _ctx.StudentProfiles
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new ePraksaNotFoundException(
                "Student profile not found.");

        
        entity.FirstName = request.FirstName;
        entity.LastName = request.LastName;
        entity.BirthDate = request.BirthDate;
        entity.Faculty = request.Faculty;
        entity.CityId = request.CityId;

   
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
