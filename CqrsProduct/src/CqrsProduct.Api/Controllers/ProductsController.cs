using CqrsProduct.Application.Commands.CreateProduct;
using CqrsProduct.Application.Commands.DeleteProduct;
using CqrsProduct.Application.Commands.UpdateProduct;
using CqrsProduct.Application.Dtos;
using CqrsProduct.Application.Queries.GetAllProducts;
using CqrsProduct.Application.Queries.GetProductById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CqrsProduct.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateProductCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet]
        public async Task<ICollection<ProductDto>> GetAll()
        {
            var command = new GetAllProductQuery();
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var command = new GetProductByIdQuery(id);
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpPut]
        public async Task<ActionResult> Update(UpdateProductCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var command = new DeleteProductCommand(id);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
