using ePraksa.Application.Abstractions;
using ePraksa.Application.Modules.StudentProfile.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace ePraksa.Application.Modules.StudentProfile.Commands.UploadCv;

public sealed class UploadStudentCvCommandHandler
    : IRequestHandler<UploadStudentCvCommand, StudentProfileDto>
{
    private readonly IAppDbContext _ctx;
    private readonly IAppCurrentUser _currentUser;
    private readonly IConfiguration _configuration;

    public UploadStudentCvCommandHandler(
        IAppDbContext ctx,
        IAppCurrentUser currentUser,
        IConfiguration configuration)
    {
        _ctx = ctx;
        _currentUser = currentUser;
        _configuration = configuration;
    }

    public async Task<StudentProfileDto> Handle(UploadStudentCvCommand request, CancellationToken ct)
    {
        if (!_currentUser.UserId.HasValue)
            throw new ePraksaNotFoundException("User not authenticated.");

        var entity = await _ctx.StudentProfiles
            .Include(x => x.StudentTechnologies)
            .ThenInclude(st => st.Technology)
            .FirstOrDefaultAsync(x => x.UserId == _currentUser.UserId.Value, ct);

        if (entity is null)
            throw new ePraksaNotFoundException("Student profile not found.");

        // Validate file
        if (request.FileStream == null || request.ContentLength == 0)
            throw new ePraksaBusinessRuleException("FILE_REQUIRED", "File is required.");

        var extension = Path.GetExtension(request.FileName).ToLowerInvariant();
        if (extension != ".pdf")
            throw new ePraksaBusinessRuleException("INVALID_FILE_TYPE", "Only PDF files are allowed.");

        const long maxFileSize = 5 * 1024 * 1024; // 5MB
        if (request.ContentLength > maxFileSize)
            throw new ePraksaBusinessRuleException("FILE_TOO_LARGE", "File size must not exceed 5MB.");

        // Determine storage path
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "cvs");

        // Create directory if it doesn't exist
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        // Delete old CV if exists
        if (!string.IsNullOrEmpty(entity.CvFilePath))
        {
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", entity.CvFilePath.TrimStart('/'));
            if (File.Exists(oldFilePath))
                File.Delete(oldFilePath);
        }

        // Generate unique filename
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var fileName = $"{_currentUser.UserId}_{timestamp}.pdf";
        var filePath = Path.Combine(uploadsFolder, fileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await request.FileStream.CopyToAsync(stream, ct);
        }

        // Update entity with relative path and original name
        entity.CvFilePath = $"/uploads/cvs/{fileName}";
        entity.CvFileName = request.FileName;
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
            CvFilePath = entity.CvFilePath,
            CvFileName = entity.CvFileName,
            CvUploadDate = File.Exists(filePath) ? File.GetCreationTime(filePath) : null
        };
    }
}
