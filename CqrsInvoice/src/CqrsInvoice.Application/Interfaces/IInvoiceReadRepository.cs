using CqrsInvoice.Domain.Entities;

namespace CqrsInvoice.Application.Interfaces;

public interface IInvoiceReadRepository
{
    Task<Invoice?> GetByIdAsync(int id);
    Task<List<Invoice>> GetAllAsync();
}
