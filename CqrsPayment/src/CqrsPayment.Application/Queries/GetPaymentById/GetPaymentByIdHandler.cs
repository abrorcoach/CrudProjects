using CqrsPayment.Application.Dtos;
using CqrsPayment.Application.Interfaces;
using MediatR;

namespace CqrsPayment.Application.Queries.GetPaymentById;

public class GetPaymentByIdHandler : IRequestHandler<GetPaymentByIdQuery, PaymentDto>
{
    private readonly IPaymentReadRepository _readRepo;

    public GetPaymentByIdHandler(IPaymentReadRepository readRepo)
    {
        _readRepo = readRepo;
    }

    public async Task<PaymentDto> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
    {
        var payment = await _readRepo.GetByIdAsync(request.PaymentId);

        if (payment == null)
        {
            throw new Exception($"Payment with ID {request.PaymentId} not found");
        }

        var paymentDto = new PaymentDto
        {
            PaymentId = payment.PaymentId,
            Date = payment.Date,
            Amount = payment.Amount,
            Method = payment.Method,
            Status = payment.Status,
            Currency = payment.Currency,
            TransactionId = payment.TransactionId,
            CustomerId = payment.CustomerId,
            InvoiceId = payment.InvoiceId,
            Notes = payment.Notes
        };

        return paymentDto;
    }
}