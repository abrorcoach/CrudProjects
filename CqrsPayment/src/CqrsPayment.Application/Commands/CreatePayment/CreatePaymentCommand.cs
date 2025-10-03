using MediatR;

namespace CqrsPayment.Application.Commands.CreatePayment;

public record CreatePaymentCommand(
    DateTime Date,
    double Amount,
    string Method,
    string Status,
    string Currency,
    string TransactionId,
    int CustomerId,
    int InvoiceId,
    string Notes
) : IRequest<int>;
