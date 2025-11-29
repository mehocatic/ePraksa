using ePraksa.Application.Modules.StudentProfile.Commands.Create;
using ePraksa.Application.Modules.StudentProfile.Commands.Delete;
using ePraksa.Application.Modules.StudentProfile.Dtos;
using ePraksa.Application.Modules.StudentProfile.Queries.GetAll;
using ePraksa.Application.Modules.StudentProfile.Queries.GetById;

using ePraksa.Application.Modules.StudentProfiles.Commands.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;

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
}
