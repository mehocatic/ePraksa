using ePraksa.Application.Modules.Cities.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ePraksa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitiesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CitiesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/Cities
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllCitiesQuery(), ct);
        return Ok(result);
    }
}
