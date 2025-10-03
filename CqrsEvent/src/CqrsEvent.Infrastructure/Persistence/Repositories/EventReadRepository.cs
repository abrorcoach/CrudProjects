using CqrsEvent.Application.Interfaces;
using CqrsEvent.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CqrsEvent.Infrastructure.Persistence.Repositories;

public class EventReadRepository : IEventReadRepository
{
    private readonly AppDbContext _appDbContext;

    public EventReadRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<Event>> GetAllAsync()
    {
        var events = await _appDbContext.Events.ToListAsync();
        return events;
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        var events = await _appDbContext.Events
            .FirstOrDefaultAsync(e => e.Id == id);

        return events;
    }
}

