using CqrsEvent.Domain.Entities;

namespace CqrsEvent.Application.Interfaces;

public interface IEventReadRepository
{
    Task<Event?> GetByIdAsync(int id);
    Task<List<Event>> GetAllAsync();
}
