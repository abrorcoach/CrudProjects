using MediatR;

namespace CqrsPayment.Application.Commands.UpdatePayment;

public record UpdatePaymentCommand(
    int PaymentId,
    DateTime Date,
    double Amount,
    string Method,
    string Status,
    string Currency,
    string TransactionId,
    int CustomerId,
    int InvoiceId,
    string Notes
) : IRequest;
