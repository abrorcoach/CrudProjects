using CqrsProduct.Application.Interfaces;
using CqrsProduct.Domain.Entities;

namespace CqrsProduct.Infrastructure.Persistence.Repositories;

public class ProductWriteRepository : IProductWriteRepository
{
    private readonly AppDbContext _appDbContext;

    public ProductWriteRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<int> AddAsync(Product product)
    {
        await _appDbContext.Products.AddAsync(product);
        await _appDbContext.SaveChangesAsync();
        return product.Id;
    }

    public async Task DeleteAsync(Product product)
    {
        var existingProduct = await _appDbContext.Products.FindAsync(product.Id);
        if (existingProduct != null)
        {
            _appDbContext.Products.Remove(existingProduct);
            await _appDbContext.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Product product)
    {
        _appDbContext.Products.Update(product);
        await _appDbContext.SaveChangesAsync();
    }
}
