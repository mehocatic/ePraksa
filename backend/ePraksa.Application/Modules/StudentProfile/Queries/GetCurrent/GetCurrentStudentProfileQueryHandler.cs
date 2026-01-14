using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.StudentProfile.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.StudentProfile.Queries.GetCurrent;

public sealed class GetCurrentStudentProfileQueryHandler
    : IRequestHandler<GetCurrentStudentProfileQuery, StudentProfileDto>
{
    private readonly IAppDbContext _ctx;
    private readonly IAppCurrentUser _currentUser;

    public GetCurrentStudentProfileQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    {
        _ctx = ctx;
        _currentUser = currentUser;
    }

    public async Task<StudentProfileDto> Handle(GetCurrentStudentProfileQuery request, CancellationToken ct)
    {
        if (!_currentUser.UserId.HasValue)
            throw new ePraksaNotFoundException("User not authenticated.");

        var entity = await _ctx.StudentProfiles
            .Include(x => x.StudentTechnologies)
            .ThenInclude(st => st.Technology)
            .FirstOrDefaultAsync(x => x.UserId == _currentUser.UserId.Value, ct);

        if (entity is null)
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
            CvFileName = entity.CvFileName,
            CvUploadDate = !string.IsNullOrEmpty(entity.CvFilePath) && System.IO.File.Exists(entity.CvFilePath)
                ? System.IO.File.GetCreationTime(entity.CvFilePath)
                : null
        };
    }
}
