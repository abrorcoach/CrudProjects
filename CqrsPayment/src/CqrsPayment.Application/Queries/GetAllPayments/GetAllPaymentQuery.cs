using CqrsPayment.Application.Dtos;
using MediatR;

namespace CqrsPayment.Application.Queries.GetAllPayments;

public record GetAllPaymentQuery() : IRequest<ICollection<PaymentDto>>;