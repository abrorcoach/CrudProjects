using CqrsPayment.Application.Interfaces;
using CqrsPayment.Domain.Entities;
using MediatR;

namespace CqrsPayment.Application.Commands.UpdatePayment;

public class UpdatePaymentHandler : IRequestHandler<UpdatePaymentCommand>
{
    private readonly IPaymentWriteRepository _writeRepo;

    public UpdatePaymentHandler(IPaymentWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(UpdatePaymentCommand request, CancellationToken cancellationToken)
    {
        var entity = new Payment
        {
            PaymentId = request.PaymentId,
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

        await _writeRepo.UpdateAsync(entity);
    }
}
