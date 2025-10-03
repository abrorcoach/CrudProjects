using MediatR;

namespace CqrsProduct.Application.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string Description,
    double Price,
    string SKU,
    string Category,
    int StockQuantity,
    string Manufacturer,
    double Weight,
    string Dimensions,
    DateTime ReleaseDate
) : IRequest<int>;