using CqrsProduct.Application.Dtos;
using CqrsProduct.Application.Interfaces;
using MediatR;

namespace CqrsProduct.Application.Queries.GetProductById;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    private readonly IProductReadRepository _readRepo;

    public GetProductByIdHandler(IProductReadRepository readRepo)
    {
        _readRepo = readRepo;
    }

    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _readRepo.GetByIdAsync(request.Id);

        if (product == null)
        {
            throw new Exception($"Product with ID {request.Id} not found");
        }

        var productDto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            SKU = product.SKU,
            Category = product.Category,
            StockQuantity = product.StockQuantity,
            Manufacturer = product.Manufacturer,
            Weight = product.Weight,
            Dimensions = product.Dimensions,
            ReleaseDate = product.ReleaseDate
        };

        return productDto;
    }
}
