using CqrsProduct.Application.Dtos;
using MediatR;

namespace CqrsProduct.Application.Queries.GetAllProducts;

public record GetAllProductQuery() : IRequest<ICollection<ProductDto>>;
