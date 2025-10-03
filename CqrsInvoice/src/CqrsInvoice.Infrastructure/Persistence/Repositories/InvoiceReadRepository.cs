using CqrsInvoice.Application.Interfaces;
using CqrsInvoice.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CqrsInvoice.Infrastructure.Persistence.Repositories;

public class InvoiceReadRepository : IInvoiceReadRepository
{
    private readonly AppDbContext _appDbContext;

    public InvoiceReadRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<Invoice>> GetAllAsync()
    {
        var invoice = await _appDbContext.Invoices.ToListAsync();
        return invoice;
    }

    public async Task<Invoice?> GetByIdAsync(int id)
    {
        var inv = await _appDbContext.Invoices
           .FirstOrDefaultAsync(e => e.Id == id);

        return inv;
    }
}
