using CqrsPayment.Application.Interfaces;
using CqrsPayment.Domain.Entities;

namespace CqrsPayment.Infrastructure.Persistence.Repositories;

public class PaymentWriteRepository : IPaymentWriteRepository
{
    private readonly AppDbContext _appDbContext;

    public PaymentWriteRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<int> AddAsync(Payment payment)
    {
        await _appDbContext.Payments.AddAsync(payment);
        await _appDbContext.SaveChangesAsync();
        return payment.PaymentId;
    }

    public async Task DeleteAsync(Payment payment)
    {
        var existingPayment = await _appDbContext.Payments.FindAsync(payment.PaymentId);
        if (existingPayment != null)
        {
            _appDbContext.Payments.Remove(existingPayment);
            await _appDbContext.SaveChangesAsync();
        }
    }
    public async Task UpdateAsync(Payment payment)
    {
        _appDbContext.Payments.Update(payment);
        await _appDbContext.SaveChangesAsync();
    }
}
