using CqrsProduct.Application.Interfaces;
using CqrsProduct.Domain.Entities;
using MediatR;

namespace CqrsProduct.Application.Commands.CreateProduct;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IProductWriteRepository _writeRepo;

    public CreateProductHandler(IProductWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var entity = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            SKU = request.SKU,
            Category = request.Category,
            StockQuantity = request.StockQuantity,
            Manufacturer = request.Manufacturer,
            Weight = request.Weight,
            Dimensions = request.Dimensions,
            ReleaseDate = request.ReleaseDate
        };

        var productId = await _writeRepo.AddAsync(entity);
        return productId;
    }
}
