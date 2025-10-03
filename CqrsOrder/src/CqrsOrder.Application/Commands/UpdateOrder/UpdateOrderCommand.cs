using MediatR;

namespace CqrsOrder.Application.Commands.UpdateOrder;

public record UpdateOrderCommand(
    int OrderId,
    int CustomerId,
    DateTime Date,
    double TotalAmount,
    string Status,
    string PaymentMethod,
    string ShippingAddress,
    string BillingAddress,
    int ItemsCount,
    string Notes
) : IRequest;