using CqrsTicket.Application.Interfaces;
using CqrsTicket.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CqrsTicket.Infrastructure.Persistence.Repotisories;

public class TicketReadRepository : ITicketReadRepository
{
    private readonly AppDbContext _appDbContext;

    public TicketReadRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<Ticket>> GetAllAsync()
    {
        var ticket = await _appDbContext.Tickets.ToListAsync();
        return ticket;
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        var inv = await _appDbContext.Tickets
           .FirstOrDefaultAsync(e => e.Id == id);

        return inv;
    }
}
