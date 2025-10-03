using CqrsRestaurant.Application.Commands.CreateRestaurant;
using CqrsRestaurant.Application.Commands.DeleteRestaurant;
using CqrsRestaurant.Application.Commands.UpdateRestaurant;
using CqrsRestaurant.Application.Dtos;
using CqrsRestaurant.Application.Queries.GetAllRestaurants;
using CqrsRestaurant.Application.Queries.GetRestaurantById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CqrsRestaurant.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RestaurantsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateRestaurantCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ICollection<RestaurantDto>> GetAll()
        {
            var command = new GetAllRestaurantQuery();
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RestaurantDto>> GetById(int id)
        {
            var command = new GetRestaurantByIdQuery(id);
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpPut]
        public async Task<ActionResult> Update(UpdateRestaurantCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteRestaurantCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
