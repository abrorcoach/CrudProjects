using CqrsOrder.Application.Dtos;
using CqrsOrder.Application.Interfaces;
using MediatR;

namespace CqrsOrder.Application.Queries.GetOrderById;

public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly IOrderReadRepository _readRepo;

    public GetOrderByIdHandler(IOrderReadRepository readRepo)
    {
        _readRepo = readRepo;
    }

    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _readRepo.GetByIdAsync(request.OrderId);

        if (order == null)
        {
            throw new Exception($"Order with ID {request.OrderId} not found");
        }

        var orderDto = new OrderDto
        {
            OrderId = order.OrderId,
            CustomerId = order.CustomerId,
            Date = order.Date,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            PaymentMethod = order.PaymentMethod,
            ShippingAddress = order.ShippingAddress,
            BillingAddress = order.BillingAddress,
            ItemsCount = order.ItemsCount,
            Notes = order.Notes
        };

        return orderDto;
    }
}