using CqrsProduct.Application.Interfaces;
using CqrsProduct.Domain.Entities;
using MediatR;

namespace CqrsProduct.Application.Commands.UpdateProduct;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand>
{
    private readonly IProductWriteRepository _writeRepo;

    public UpdateProductHandler(IProductWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var entity = new Product
        {
            Id = request.Id,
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

        await _writeRepo.UpdateAsync(entity);
    }
}
