using CqrsInvoice.Application.Interfaces;
using CqrsInvoice.Domain.Entities;

namespace CqrsInvoice.Infrastructure.Persistence.Repositories;

public class InvoiceWriteRepository : IInvoiceWriteRepository
{
    private readonly AppDbContext _appDbContext;

    public InvoiceWriteRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<int> AddAsync(Invoice invoice)
    {
        await _appDbContext.Invoices.AddAsync(invoice);
        await _appDbContext.SaveChangesAsync();
        return invoice.Id;
    }

    public async Task DeleteAsync(Invoice invoice)
    {
        var existingInvoice = await _appDbContext.Invoices.FindAsync(invoice.Id);
        if (existingInvoice != null)
        {
            _appDbContext.Invoices.Remove(existingInvoice);
            await _appDbContext.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Invoice invoice)
    {
        _appDbContext.Invoices.Update(invoice);
        await _appDbContext.SaveChangesAsync();
    }
}
