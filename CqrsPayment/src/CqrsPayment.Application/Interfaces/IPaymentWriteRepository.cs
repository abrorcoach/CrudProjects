using CqrsPayment.Domain.Entities;

namespace CqrsPayment.Application.Interfaces;

public interface IPaymentWriteRepository
{
    Task<int> AddAsync(Payment payment);
    Task UpdateAsync(Payment payment);
    Task DeleteAsync(Payment payment);
}
