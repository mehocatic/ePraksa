using ePraksa.Application.Modules.StudentInternships.Commands.Create;
using ePraksa.Application.Modules.StudentInternships.Commands.Update;
using ePraksa.Application.Modules.StudentInternships.Commands.Delete;
using ePraksa.Application.Modules.StudentInternships.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ePraksa.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentInternshipsController : ControllerBase
    {
        private readonly ISender _sender;

        public StudentInternshipsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStudentInternshipCommand command)
        {
            var id = await _sender.Send(command);
            return Ok(id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentInternshipCommand command)
        {
            if (id != command.Id) return BadRequest();
            await _sender.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _sender.Send(new DeleteStudentInternshipCommand { Id = id });
            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _sender.Send(new GetAllStudentInternshipsQuery());
            return Ok(result);
        }
    }
}
