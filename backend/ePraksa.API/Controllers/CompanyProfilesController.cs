using ePraksa.Application.Modules.CompanyProfiles.Commands.Create;
using ePraksa.Application.Modules.CompanyProfiles.Commands.Disable;
using ePraksa.Application.Modules.CompanyProfiles.Commands.Enable;
using ePraksa.Application.Modules.CompanyProfiles.Commands.Update;
using ePraksa.Application.Modules.CompanyProfiles.Queries.GetAll;
using ePraksa.Application.Modules.CompanyProfiles.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ePraksa.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CompanyProfilesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CompanyProfilesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET api/companyprofiles
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllCompanyProfilesQuery());
            return Ok(result);
        }

        // GET api/companyprofiles/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetCompanyProfileByIdQuery(id));
            return Ok(result);
        }

        // POST api/companyprofiles
        [HttpPost]
        public async Task<IActionResult> Create(CreateCompanyProfileCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        // PUT api/companyprofiles/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateCompanyProfileCommand command)
        {
            if (id != command.Id)
                return BadRequest("Id mismatch.");

            await _mediator.Send(command);
            return NoContent();
        }

        // POST api/companyprofiles/{id}/disable
        [HttpPost("{id}/disable")]
        public async Task<IActionResult> Disable(int id)
        {
            await _mediator.Send(new DisableCompanyProfileCommand(id));
            return NoContent();
        }

        // POST api/companyprofiles/{id}/enable
        [HttpPost("{id}/enable")]
        public async Task<IActionResult> Enable(int id)
        {
            await _mediator.Send(new EnableCompanyProfileCommand(id));
            return NoContent();
        }
    }
}
