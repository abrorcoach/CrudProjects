using CqrsMusicAlbum.Application.Commands.CreateMusicAlbum;
using CqrsMusicAlbum.Application.Commands.DeleteMusicAlbum;
using CqrsMusicAlbum.Application.Commands.UpdateMusicAlbum;
using CqrsMusicAlbum.Application.Dtos;
using CqrsMusicAlbum.Application.Queries.GetAllMusicAlbums;
using CqrsMusicAlbum.Application.Queries.GetMusicAlbumById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CqrsMusicAlbum.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MusicAlbumsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MusicAlbumsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateMusicAlbumCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ICollection<MusicAlbumDto>> GetAll()
        {
            var command = new GetAllMusicAlbumQuery();
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MusicAlbumDto>> GetById(int id)
        {
            var command = new GetMusicAlbumByIdQuery(id);
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpPut]
        public async Task<ActionResult> Update(UpdateMusicAlbumCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteMusicAlbumCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
