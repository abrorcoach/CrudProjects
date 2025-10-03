using CqrsOrder.Application.Interfaces;
using CqrsOrder.Domain.Entities;

namespace CqrsOrder.Infrastructure.Persistence.Repositories;

public class OrderWriteRepository : IOrderWriteRepository
{
    private readonly AppDbContext _appDbContext;

    public OrderWriteRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<int> AddAsync(Order order)
    {
        await _appDbContext.Orders.AddAsync(order);
        await _appDbContext.SaveChangesAsync();
        return order.OrderId;
    }

    public async Task DeleteAsync(Order order)
    {
        var existingOrder = await _appDbContext.Orders.FindAsync(order.OrderId);
        if (existingOrder != null)
        {
            _appDbContext.Orders.Remove(existingOrder);
            await _appDbContext.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Order order)
    {
        _appDbContext.Orders.Update(order);
        await _appDbContext.SaveChangesAsync();
    }
}