using CqrsPayment.Domain.Entities;

namespace CqrsPayment.Application.Interfaces;

public interface IPaymentReadRepository
{
    Task<Payment?> GetByIdAsync(int id);
    Task<List<Payment>> GetAllAsync();
}
