using CqrsPayment.Application.Dtos;
using CqrsPayment.Application.Interfaces;
using MediatR;

namespace CqrsPayment.Application.Queries.GetAllPayments;

public class GetAllPaymentHandler : IRequestHandler<GetAllPaymentQuery, ICollection<PaymentDto>>
{
    private readonly IPaymentReadRepository _readRepo;

    public GetAllPaymentHandler(IPaymentReadRepository repo)
    {
        _readRepo = repo;
    }

    public async Task<ICollection<PaymentDto>> Handle(GetAllPaymentQuery request, CancellationToken cancellationToken)
    {
        var payments = await _readRepo.GetAllAsync();
        var paymentDtos = payments.Select(p => new PaymentDto
        {
            PaymentId = p.PaymentId,
            Date = p.Date,
            Amount = p.Amount,
            Method = p.Method,
            Status = p.Status,
            Currency = p.Currency,
            TransactionId = p.TransactionId,
            CustomerId = p.CustomerId,
            InvoiceId = p.InvoiceId,
            Notes = p.Notes
        }).ToList();

        return paymentDtos;
    }
}
