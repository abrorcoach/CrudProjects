using MediatR;

namespace CqrsOrder.Application.Commands.CreateOrder;

public record CreateOrderCommand(
    int CustomerId,
    DateTime Date,
    double TotalAmount,
    string Status,
    string PaymentMethod,
    string ShippingAddress,
    string BillingAddress,
    int ItemsCount,
    string Notes
) : IRequest<int>;
