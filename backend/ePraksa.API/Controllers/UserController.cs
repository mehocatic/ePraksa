using ePraksa.Application.Modules.User.Commands.DisableUser;
using ePraksa.Application.Modules.User.Commands.EnableUser;
using ePraksa.Application.Modules.Users.Commands;
using ePraksa.Application.Modules.Users.Dtos;
using ePraksa.Application.Modules.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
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

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllUsersQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUserByIdQuery(id), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    [HttpPost("{id}/enable")]
    public async Task<IActionResult> Enable(int id)
    {
        await _mediator.Send(new EnableUserCommand(id));
        return Ok();
    }

    [HttpPost("{id}/disable")]
    public async Task<IActionResult> Disable(int id)
    {
        await _mediator.Send(new DisableUserCommand(id));
        return Ok();
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<UserDto>> Update(int id, [FromBody] UpdateUserCommand request, CancellationToken ct)
    {
        if (id != request.Id)
            return BadRequest("ID mismatch.");
        var result = await _mediator.Send(request, ct);
        return Ok(result);
    }

    //[HttpDelete("{id:int}")]
    //public async Task<IActionResult> Delete(int id, CancellationToken ct)
    //{
    //    await _mediator.Send(new DeleteUserCommand(id), ct);
    //    return NoContent();
    //}
}

