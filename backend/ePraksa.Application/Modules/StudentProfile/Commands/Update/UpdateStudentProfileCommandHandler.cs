using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.StudentProfile.Dtos;
using ePraksa.Domain.Entities.Students;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Modules.StudentProfile.Commands.Update;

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
            .Include(x => x.StudentTechnologies)
            .ThenInclude(st => st.Technology)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null)
            throw new ePraksaNotFoundException(
                "Student profile not found.");


        entity.FirstName = request.FirstName;
        entity.LastName = request.LastName;
        entity.BirthDate = request.BirthDate;
        entity.Faculty = request.Faculty;
        entity.CityId = request.CityId;

        // Handle technologies if provided
        if (!string.IsNullOrWhiteSpace(request.Technologies))
        {
            // Parse comma-separated technology names
            var technologyNames = request.Technologies
                .Split(',')
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            // Remove existing student technologies
            entity.StudentTechnologies.Clear();

            // Process each technology
            foreach (var techName in technologyNames)
            {
                // Check if technology exists (case-insensitive)
                var existingTech = await _ctx.Technologies
                    .FirstOrDefaultAsync(t => t.Name.ToLower() == techName.ToLower(), ct);

                if (existingTech == null)
                {
                    // Create new technology
                    existingTech = new Domain.Entities.Shared.Technology { Name = techName };
                    _ctx.Technologies.Add(existingTech);
                    await _ctx.SaveChangesAsync(ct);
                }

                // Add student technology link
                entity.StudentTechnologies.Add(new Domain.Entities.Students.StudentTechnology
                {
                    ProfileId = entity.Id,
                    TechnologyId = existingTech.Id
                });
            }
        }


        await _ctx.SaveChangesAsync(ct);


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
            CvFilePath = entity.CvFilePath
        };
    }
}
