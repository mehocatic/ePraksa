using ePraksa.Application.Modules.Internships.Commands.Enable;

using ePraksa.Application.Internships.Queries.GetInternshipById;
using ePraksa.Application.Internships.Queries.GetInternships;
using ePraksa.Application.Modules.Internships.Commands.Create;
using ePraksa.Application.Modules.Internships.Commands.Disable;
using ePraksa.Application.Modules.Internships.Commands.UpdateInternship;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ePraksa.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InternshipsController : ControllerBase
    {
        private readonly ISender _sender;

        public InternshipsController(ISender sender)
        {
            _sender = sender;
        }

        // GET: api/internships?companyId=1&searchTerm=c#&onlyActive=true
        [HttpGet]
        public async Task<IActionResult> GetInternships([FromQuery] GetAllInternshipsQuery query)
        {
            var result = await _sender.Send(query);
            return Ok(result);
        }

        // GET: api/internships/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInternshipById(int id)
        {
            var result = await _sender.Send(new GetInternshipByIdQuery(id));

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        // POST: api/internships
        [HttpPost]
        public async Task<IActionResult> CreateInternship([FromBody] CreateInternshipCommand command)
        {
            var internshipId = await _sender.Send(command);

            return CreatedAtAction(nameof(GetInternshipById), new { id = internshipId }, internshipId);
        }

        // PUT: api/internships/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInternship(int id, [FromBody] UpdateInternshipCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest("ID mismatch between route and body.");
            }

            await _sender.Send(command);

            return NoContent(); 
        }

        // PATCH: api/internships/5/disable (Soft Delete)
        [HttpPatch("{id}/disable")]
        public async Task<IActionResult> DisableInternship(int id)
        {
            await _sender.Send(new DisableInternshipCommand(id));
            return NoContent();
        }

        // PATCH: api/internships/5/activate (Reactivate)
        [HttpPatch("{id}/activate")]
        public async Task<IActionResult> ActivateInternship(int id)
        {
            await _sender.Send(new EnableInternshipCommand(id));
            return NoContent();
        }
    }
}
