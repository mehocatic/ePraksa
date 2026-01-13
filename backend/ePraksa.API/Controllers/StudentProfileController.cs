using ePraksa.Application.Modules.StudentProfile.Commands.Create;
using ePraksa.Application.Modules.StudentProfile.Commands.Delete;
using ePraksa.Application.Modules.StudentProfile.Dtos;
using ePraksa.Application.Modules.StudentProfile.Queries.GetAll;
using ePraksa.Application.Modules.StudentProfile.Queries.GetById;
using ePraksa.Application.Modules.StudentProfile.Queries.GetCurrent;

using ePraksa.Application.Modules.StudentProfile.Commands.Update;
using ePraksa.Application.Modules.StudentProfile.Commands.UploadCv;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace ePraksa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentProfilesController : ControllerBase
{
    private readonly IMediator _mediator;

    public StudentProfilesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/StudentProfiles
    [HttpGet]
    public async Task<ActionResult<List<StudentProfileDto>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllStudentProfilesQuery(), ct);
        return Ok(result);
    }

    // GET: api/StudentProfiles/current
    [HttpGet("current")]
    public async Task<ActionResult<StudentProfileDto>> GetCurrent(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCurrentStudentProfileQuery(), ct);
        return Ok(result);
    }

    // GET: api/StudentProfiles/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentProfileDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetStudentProfileByIdQuery(id), ct);
        return Ok(result);
    }

    // POST: api/StudentProfiles
    [HttpPost]
    public async Task<ActionResult<StudentProfileDto>> Create([FromBody] CreateStudentProfileCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    // PUT: api/StudentProfiles/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentProfileDto>> Update(int id, [FromBody] UpdateStudentProfileCommand command, CancellationToken ct)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch.");

        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    // DELETE: api/StudentProfiles/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteStudentProfileCommand(id), ct);
        return NoContent();
    }

    public record UploadCvRequest(IFormFile File);

    // POST: api/StudentProfiles/current/cv
    [HttpPost("current/cv")]
    public async Task<ActionResult<StudentProfileDto>> UploadCv([FromForm] UploadCvRequest request, CancellationToken ct)
    {
        if (request.File == null)
            return BadRequest("No file uploaded.");

        using var stream = request.File.OpenReadStream();
        var command = new UploadStudentCvCommand(stream, request.File.FileName, request.File.Length);
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    // GET: api/StudentProfiles/current/cv
    [HttpGet("current/cv")]
    public async Task<IActionResult> DownloadCv(CancellationToken ct)
    {
        var profile = await _mediator.Send(new GetCurrentStudentProfileQuery(), ct);

        if (string.IsNullOrEmpty(profile.CvFilePath))
            return NotFound("No CV uploaded.");

        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", profile.CvFilePath.TrimStart('/'));

        if (!System.IO.File.Exists(filePath))
            return NotFound("CV file not found.");

        var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath, ct);
        return File(fileBytes, "application/pdf", $"CV_{profile.FirstName}_{profile.LastName}.pdf");
    }
}
