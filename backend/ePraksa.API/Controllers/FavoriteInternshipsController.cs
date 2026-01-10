using ePraksa.Application.Modules.FavoriteInternships.Commands.Create;
using ePraksa.Application.Modules.FavoriteInternships.Commands.Delete;
using ePraksa.Application.Modules.FavoriteInternships.Queries.GetAll;
using ePraksa.Application.Modules.FavoriteInternships.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ePraksa.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Favorites are user-specific, so require auth
    public class FavoriteInternshipsController : ControllerBase
    {
        private readonly ISender _sender;

        public FavoriteInternshipsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFavoriteInternshipCommand command)
        {
            var id = await _sender.Send(command);
            return Ok(id);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _sender.Send(new DeleteFavoriteInternshipCommand(id));
            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _sender.Send(new GetAllFavoriteInternshipsQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _sender.Send(new GetFavoriteInternshipByIdQuery(id));
            return Ok(result);
        }
    }
}
