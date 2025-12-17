using ePraksa.Application.Modules.User.Commands.DisableUser;
using ePraksa.Application.Modules.User.Commands.EnableUser;
using ePraksa.Application.Modules.Users.Commands.Create;
using ePraksa.Application.Modules.Users.Commands.CreateUser;
using ePraksa.Application.Modules.Users.Commands.Disable;
using ePraksa.Application.Modules.Users.Commands.EnableUser;
using ePraksa.Application.Modules.Users.Commands.Update;
using ePraksa.Application.Modules.Users.Queries.GetAll;
using ePraksa.Application.Modules.Users.Queries.GetAll;
using ePraksa.Application.Modules.Users.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ePraksa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/users
    [HttpGet]
    public async Task<ActionResult<List<getlAllUsersQueryDto>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllUsersQuery(), ct);
        return Ok(result);
    }

    // GET: api/users/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GetUserByIdQueryDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUserByIdQuery(id), ct);
        return Ok(result);
    }

    // POST: api/users
    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<CreateUserCommandDto>> Create([FromBody] CreateUserCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    // PUT: api/users/5
    [HttpPut("{id:int}/update")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserCommand request, CancellationToken ct)
    {
        if (id != request.Id)
            return BadRequest("ID mismatch.");

        await _mediator.Send(request, ct);

        return NoContent();
    }

    // POST: api/users/5/enable
    [HttpPost("{id:int}/enable")]
    public async Task<IActionResult> Enable(int id, CancellationToken ct)
    {
        await _mediator.Send(new EnableUserCommand(id), ct);
        return Ok();
    }

    // POST: api/users/5/disable
    [HttpPost("{id:int}/disable")]
    public async Task<IActionResult> Disable(int id, CancellationToken ct)
    {
        await _mediator.Send(new DisableUserCommand(id), ct);
        return Ok();
    }
}
