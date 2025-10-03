using CqrsPayment.Application.Commands.CreatePayment;
using CqrsPayment.Application.Commands.DeletePayment;
using CqrsPayment.Application.Commands.UpdatePayment;
using CqrsPayment.Application.Dtos;
using CqrsPayment.Application.Queries.GetAllPayments;
using CqrsPayment.Application.Queries.GetPaymentById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CqrsPayment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PaymentsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<ActionResult<int>> Create(CreatePaymentCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ICollection<PaymentDto>> GetAll()
        {
            var command = new GetAllPaymentQuery();
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentDto>> GetById(int id)
        {
            var command = new GetPaymentByIdQuery(id);
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpPut]
        public async Task<ActionResult> Update(UpdatePaymentCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeletePaymentCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
