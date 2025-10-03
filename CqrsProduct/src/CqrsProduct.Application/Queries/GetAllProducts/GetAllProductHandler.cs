using CqrsProduct.Application.Dtos;
using CqrsProduct.Application.Interfaces;
using MediatR;

namespace CqrsProduct.Application.Queries.GetAllProducts;

public class GetAllProductHandler : IRequestHandler<GetAllProductQuery, ICollection<ProductDto>>
{
    private readonly IProductReadRepository _readRepo;

    public GetAllProductHandler(IProductReadRepository repo)
    {
        _readRepo = repo;
    }

    public async Task<ICollection<ProductDto>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
    {
        var products = await _readRepo.GetAllAsync();
        var productDtos = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            SKU = p.SKU,
            Category = p.Category,
            StockQuantity = p.StockQuantity,
            Manufacturer = p.Manufacturer,
            Weight = p.Weight,
            Dimensions = p.Dimensions,
            ReleaseDate = p.ReleaseDate
        }).ToList();

        return productDtos;
    }
}