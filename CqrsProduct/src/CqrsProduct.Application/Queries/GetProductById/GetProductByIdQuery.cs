using CqrsProduct.Application.Dtos;
using MediatR;

namespace CqrsProduct.Application.Queries.GetProductById;

public record GetProductByIdQuery(int Id) : IRequest<ProductDto>;
