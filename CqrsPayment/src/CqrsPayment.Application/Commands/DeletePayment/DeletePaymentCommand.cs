using MediatR;

namespace CqrsPayment.Application.Commands.DeletePayment;

public record DeletePaymentCommand(int PaymentId) : IRequest;
