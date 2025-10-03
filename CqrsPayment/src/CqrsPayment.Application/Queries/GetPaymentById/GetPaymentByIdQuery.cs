using CqrsPayment.Application.Dtos;
using MediatR;

namespace CqrsPayment.Application.Queries.GetPaymentById;

public record GetPaymentByIdQuery(int PaymentId) : IRequest<PaymentDto>;