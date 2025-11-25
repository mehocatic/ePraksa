using ePraksa.Application.Modules.Technologies.Commands.Create;
using ePraksa.Application.Modules.Technologies.Commands.Delete;
using ePraksa.Application.Modules.Technologies.Commands.Update;
using ePraksa.Application.Modules.Technologies.Dtos;
using ePraksa.Application.Modules.Technologies.Queries.GetAll;
using ePraksa.Application.Modules.Technologies.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ePraksa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TechnologiesController : ControllerBase
{
    private readonly IMediator _mediator;

    public TechnologiesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/technologies
    [HttpGet]
    public async Task<ActionResult<List<TechnologyDto>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllTechnologiesQuery(), ct);
        return Ok(result);
    }

    // GET: api/technologies/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TechnologyDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetTechnologyByIdQuery(id), ct);
        return Ok(result);
    }

    // POST: api/technologies
    [HttpPost]
    public async Task<ActionResult<TechnologyDto>> Create([FromBody] CreateTechnologyCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    // PUT: api/technologies/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TechnologyDto>> Update(int id, [FromBody] UpdateTechnologyCommand request, CancellationToken ct)
    {
        if (id != request.Id)
            return BadRequest("ID mismatch.");

        var result = await _mediator.Send(request, ct);
        return Ok(result);
    }

    // DELETE: api/technologies/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteTechnologyCommand(id), ct);
        return NoContent();
    }
}
