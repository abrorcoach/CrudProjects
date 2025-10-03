using CqrsTicket.Application.Interfaces;
using CqrsTicket.Domain.Entities;

namespace CqrsTicket.Infrastructure.Persistence.Repotisories;

public class TicketWriteRepository : ITicketWriteRepository
{
    private readonly AppDbContext _appDbContext;

    public TicketWriteRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<int> AddAsync(Ticket ticket)
    {
        await _appDbContext.Tickets.AddAsync(ticket);
        await _appDbContext.SaveChangesAsync();
        return ticket.Id;
    }

    public async Task DeleteAsync(Ticket ticket)
    {
        var existingInvoice = await _appDbContext.Tickets.FindAsync(ticket.Id);
        if (existingInvoice != null)
        {
            _appDbContext.Tickets.Remove(existingInvoice);
            await _appDbContext.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Ticket ticket)
    {
        _appDbContext.Tickets.Update(ticket);
        await _appDbContext.SaveChangesAsync();
    }
}
