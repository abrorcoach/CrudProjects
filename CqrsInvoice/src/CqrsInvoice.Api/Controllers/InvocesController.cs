using CqrsInvoice.Application.Commands.CreateInvoice;
using CqrsInvoice.Application.Commands.DeleteInvoice;
using CqrsInvoice.Application.Commands.UpdateInvoice;
using CqrsInvoice.Application.Dtos;
using CqrsInvoice.Application.Queries.GetAllInvoces;
using CqrsInvoice.Application.Queries.GetInvoiceById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CqrsInvoice.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvocesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public InvocesController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<ActionResult<long>> Create(CreateInvoiceCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ICollection<InvoiceDto>> GetAll()
        {
            var command = new GetAllInvoiceQuery();
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InvoiceDto>> GetById(int id)
        {
            var command = new GetInvoiceByIdQuery(id);
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpPut]
        public async Task<ActionResult> Update(UpdateInvoiceCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteInvoiceCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}

