using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.StudentProfile.Queries.GetById;
using ePraksa.Application.Modules.StudentProfile.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.StudentProfile.Queries.GetById;

public sealed class GetStudentProfileByIdQueryHandler
    : IRequestHandler<GetStudentProfileByIdQuery, StudentProfileDto>
{
    private readonly IAppDbContext _ctx;

    public GetStudentProfileByIdQueryHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<StudentProfileDto> Handle(GetStudentProfileByIdQuery request, CancellationToken ct)
    {
        var entity = await _ctx.StudentProfiles
                .Include(x => x.User)
                .Include(x => x.City)
                .Include(x => x.StudentTechnologies)
                .ThenInclude(st => st.Technology)
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct);

        if (entity == null)
            throw new ePraksaNotFoundException("Student profile not found.");


        return new StudentProfileDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            BirthDate = entity.BirthDate,
            Faculty = entity.Faculty,
            CityId = entity.CityId,
            Technologies = entity.StudentTechnologies.Select(st => st.Technology.Name).ToList(),
            CvFilePath = entity.CvFilePath,
            CvFileName = entity.CvFileName
        };
    }
}
