using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.StudentProfile.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.StudentProfile.Queries.GetAll;

public sealed class GetAllStudentProfilesQueryHandler
    : IRequestHandler<GetAllStudentProfilesQuery, List<StudentProfileDto>>
{
    private readonly IAppDbContext _ctx;

    public GetAllStudentProfilesQueryHandler(IAppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<List<StudentProfileDto>> Handle(GetAllStudentProfilesQuery request, CancellationToken ct)
    {
        return await _ctx.StudentProfiles
     .Where(x => !x.IsDeleted)       // <- important
     .Include(x => x.User)
     .Include(x => x.City)
     .Include(x => x.StudentTechnologies)
     .ThenInclude(st => st.Technology)
     .AsNoTracking()
     .Select(x => new StudentProfileDto
     {
         Id = x.Id,
         UserId = x.UserId,
         FirstName = x.FirstName,
         LastName = x.LastName,
         BirthDate = x.BirthDate,
         Faculty = x.Faculty,
         CityId = x.CityId,
         Technologies = x.StudentTechnologies.Select(st => st.Technology.Name).ToList(),
         CvFilePath = x.CvFilePath,
         CvFileName = x.CvFileName
     })
     .ToListAsync(ct);
    }
}
