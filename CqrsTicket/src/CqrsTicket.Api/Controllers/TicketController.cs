using CqrsTicket.Application.Commands.CreateTicket;
using CqrsTicket.Application.Commands.DeleteTicket;
using CqrsTicket.Application.Commands.UpdateTicket;
using CqrsTicket.Application.Dtos;
using CqrsTicket.Application.Queries.GetAllTickets;
using CqrsTicket.Application.Queries.GetTicketById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CqrsTicket.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TicketController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateTicketCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ICollection<TicketDto>> GetAll()
        {
            var command = new GetAllTicketQuery();
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketDto>> GetById(int id)
        {
            var command = new GetTicketByIdQuery(id);
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpPut]
        public async Task<ActionResult> Update(UpdateTicketCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteTicketCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
