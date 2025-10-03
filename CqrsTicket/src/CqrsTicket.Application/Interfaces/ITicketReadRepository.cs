using CqrsTicket.Domain.Entities;

namespace CqrsTicket.Application.Interfaces;

public interface ITicketReadRepository
{
    Task<Ticket?> GetByIdAsync(int id);
    Task<List<Ticket>> GetAllAsync();
}
