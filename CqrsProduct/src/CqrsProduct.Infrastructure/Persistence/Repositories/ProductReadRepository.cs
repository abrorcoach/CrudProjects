using CqrsProduct.Application.Interfaces;
using CqrsProduct.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CqrsProduct.Infrastructure.Persistence.Repositories;

public class ProductReadRepository : IProductReadRepository
{
    private readonly AppDbContext _appDbContext;

    public ProductReadRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        var products = await _appDbContext.Products.ToListAsync();
        return products;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        var product = await _appDbContext.Products
            .FirstOrDefaultAsync(e => e.Id == id);

        return product;
    }
}
