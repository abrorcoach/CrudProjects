using CqrsOrder.Domain.Entities;

namespace CqrsOrder.Application.Interfaces;

public interface IOrderWriteRepository
{
    Task<int> AddAsync(Order order);
    Task UpdateAsync(Order order);
    Task DeleteAsync(Order order);
}
