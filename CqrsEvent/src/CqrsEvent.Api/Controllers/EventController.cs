using CqrsEvent.Application.Commands.CreateEvent;
using CqrsEvent.Application.Commands.DeleteEvent;
using CqrsEvent.Application.Commands.UpdateEvent;
using CqrsEvent.Application.Dtos;
using CqrsEvent.Application.Queries.GetAllEvents;
using CqrsEvent.Application.Queries.GetEventById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CqrsEvent.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EventsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateEventCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ICollection<EventDto>> GetAll()
        {
            var command = new GetAllEventQuery();
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EventDto>> GetById(int id)
        {
            var command = new GetEventByIdQuery(id);
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpPut]
        public async Task<ActionResult> Update(UpdateEventCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteEventCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
