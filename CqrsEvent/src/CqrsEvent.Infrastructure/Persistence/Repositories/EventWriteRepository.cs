using CqrsEvent.Application.Interfaces;
using CqrsEvent.Domain.Entities;
using CqrsEvent.Infrastructure.Persistence;

namespace CqrsEvent.Infrastructure.Persistence.Repositories;

public class EventWriteRepository : IEventWriteRepository
{
    private readonly AppDbContext _appDbContext;

    public EventWriteRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<int> AddAsync(Event eventItem)
    {
        await _appDbContext.Events.AddAsync(eventItem);
    await _appDbContext.SaveChangesAsync();
        return eventItem.Id;
    }

    public async Task DeleteAsync(Event eventItem)
    {
        var existingEvent = await _appDbContext.Events.FindAsync(eventItem.Id);
        if (existingEvent != null)
        {
            _appDbContext.Events.Remove(existingEvent);
            await _appDbContext.SaveChangesAsync();
}
    }

    public async Task UpdateAsync(Event eventItem)
{
    _appDbContext.Events.Update(eventItem);
    await _appDbContext.SaveChangesAsync();
}
}
