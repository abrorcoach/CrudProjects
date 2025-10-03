using CqrsPayment.Application.Interfaces;
using CqrsPayment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CqrsPayment.Infrastructure.Persistence.Repositories;

public class PaymentReadRepository : IPaymentReadRepository
{
    private readonly AppDbContext _appDbContext;

    public PaymentReadRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<Payment>> GetAllAsync()
    {
        var payment = await _appDbContext.Payments.ToListAsync();
        return payment;
    }

    public async Task<Payment?> GetByIdAsync(int id)
    {
        var inv = await _appDbContext.Payments
           .FirstOrDefaultAsync(e => e.PaymentId == id);

        return inv;
    }
}
