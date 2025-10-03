using CqrsOrder.Application.Interfaces;
using CqrsOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CqrsOrder.Infrastructure.Persistence.Repositories;

public class OrderReadRepository : IOrderReadRepository
{
    private readonly AppDbContext _appDbContext;

    public OrderReadRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<Order>> GetAllAsync()
    {
        var orders = await _appDbContext.Orders.ToListAsync();
        return orders;
    }

    public async Task<Order?> GetByIdAsync(int orderId)
    {
        var order = await _appDbContext.Orders
            .FirstOrDefaultAsync(e => e.OrderId == orderId);

        return order;
    }
}
