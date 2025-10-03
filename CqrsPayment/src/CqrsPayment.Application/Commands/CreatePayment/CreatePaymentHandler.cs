using CqrsPayment.Application.Interfaces;
using CqrsPayment.Domain.Entities;
using MediatR;

namespace CqrsPayment.Application.Commands.CreatePayment;

public class CreatePaymentHandler : IRequestHandler<CreatePaymentCommand, int>
{
    private readonly IPaymentWriteRepository _writeRepo;

    public CreatePaymentHandler(IPaymentWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task<int> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {
        var entity = new Payment
        {
            Date = request.Date,
            Amount = request.Amount,
            Method = request.Method,
            Status = request.Status,
            Currency = request.Currency,
            TransactionId = request.TransactionId,
            CustomerId = request.CustomerId,
            InvoiceId = request.InvoiceId,
            Notes = request.Notes
        };

        var paymentId = await _writeRepo.AddAsync(entity);

        return paymentId;
    }
}