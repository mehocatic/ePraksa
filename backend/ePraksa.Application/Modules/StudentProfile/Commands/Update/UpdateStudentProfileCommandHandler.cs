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
        // 1. Load the core profile entity
        var entity = await _ctx.StudentProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (entity is null || entity.IsDeleted)
            throw new ePraksaNotFoundException("Student profile not found.");

        // Update profile fields
        entity.FirstName = request.FirstName?.Trim() ?? "";
        entity.LastName = request.LastName?.Trim() ?? "";
        entity.BirthDate = request.BirthDate;
        entity.Faculty = request.Faculty?.Trim();
        entity.CityId = request.CityId;

        // 2. Load ALL relevant data for sync (ignoring all filters)
        var targetNames = (request.Technologies ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        // Load all master techs to avoid unique index issues in Tech table
        var allMasterTechs = await _ctx.Technologies.IgnoreQueryFilters().ToListAsync(ct);

        // Load all existing links for this student to avoid unique index issues in Link table
        var allLinks = await _ctx.StudentTechnologies
            .IgnoreQueryFilters()
            .Where(st => st.ProfileId == entity.Id)
            .Include(st => st.Technology)
            .ToListAsync(ct);

        // 3. Synchronize
        var processedLinks = new List<StudentTechnology>();

        foreach (var name in targetNames)
        {
            // Find/Create Master Technology
            var master = allMasterTechs.FirstOrDefault(t => t.Name.Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
                         ?? _ctx.Technologies.Local.FirstOrDefault(t => t.Name.Trim().Equals(name, StringComparison.OrdinalIgnoreCase));

            if (master == null)
            {
                master = new Domain.Entities.Shared.Technology { Name = name };
                _ctx.Technologies.Add(master);
            }
            else
            {
                master.IsDeleted = false; // Undelete globally if needed
            }

            // Find/Create/Reactivate the Link
            // We match by name because Master might be newly added (ID=0)
            var link = allLinks.FirstOrDefault(l => (master.Id != 0 && l.TechnologyId == master.Id) ||
                                                     (l.Technology != null && l.Technology.Name.Trim().Equals(name, StringComparison.OrdinalIgnoreCase)));

            if (link == null)
            {
                link = new StudentTechnology { ProfileId = entity.Id, Technology = master };
                _ctx.StudentTechnologies.Add(link);
            }
            else
            {
                link.IsDeleted = false; // Reactivate
            }

            processedLinks.Add(link);
        }

        // 4. Deactivate removed links
        foreach (var link in allLinks.Where(l => !l.IsDeleted))
        {
            if (!processedLinks.Any(pl => pl.Id == link.Id || (pl.Id == 0 && pl.Technology?.Name == link.Technology?.Name)))
            {
                link.IsDeleted = true;
            }
        }

        await _ctx.SaveChangesAsync(ct);

        // 5. Response
        var finalTechs = await _ctx.StudentTechnologies
            .Where(st => st.ProfileId == entity.Id)
            .Select(st => st.Technology.Name)
            .ToListAsync(ct);

        return new StudentProfileDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            BirthDate = entity.BirthDate,
            Faculty = entity.Faculty,
            CityId = entity.CityId,
            Technologies = finalTechs,
            CvFilePath = entity.CvFilePath,
            CvFileName = entity.CvFileName
        };
    }
}
