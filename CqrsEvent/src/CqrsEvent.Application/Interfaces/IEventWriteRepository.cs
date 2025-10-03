using CqrsEvent.Domain.Entities;

namespace CqrsEvent.Application.Interfaces;

public interface IEventWriteRepository
{
    Task<int> AddAsync(Event eventItem);
    Task UpdateAsync(Event eventItem);
    Task DeleteAsync(Event eventItem);
}
