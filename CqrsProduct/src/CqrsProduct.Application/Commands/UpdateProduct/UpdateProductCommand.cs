using MediatR;

namespace CqrsProduct.Application.Commands.UpdateProduct;

public record UpdateProductCommand(
    int Id,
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
) : IRequest;
