using CqrsTicket.Domain.Entities;

namespace CqrsTicket.Application.Interfaces;

public interface ITicketWriteRepository
{
    Task<int> AddAsync(Ticket ticket);
    Task UpdateAsync(Ticket ticket);
    Task DeleteAsync(Ticket ticket);
}
