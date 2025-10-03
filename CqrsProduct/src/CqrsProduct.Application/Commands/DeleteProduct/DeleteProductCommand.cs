using MediatR;

namespace CqrsProduct.Application.Commands.DeleteProduct;

public record DeleteProductCommand(int Id) : IRequest;