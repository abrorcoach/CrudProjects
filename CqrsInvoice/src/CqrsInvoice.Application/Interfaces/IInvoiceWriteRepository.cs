using CqrsInvoice.Domain.Entities;

namespace CqrsInvoice.Application.Interfaces;

public interface IInvoiceWriteRepository
{
    Task<int> AddAsync(Invoice invoice);
    Task UpdateAsync(Invoice invoice);
    Task DeleteAsync(Invoice invoice);
}
