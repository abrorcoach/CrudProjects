using CqrsOrder.Application.Dtos;
using CqrsOrder.Application.Interfaces;
using MediatR;

namespace CqrsOrder.Application.Queries.GetAllOrders;

public class GetAllOrderHandler : IRequestHandler<GetAllOrderQuery, ICollection<OrderDto>>
{
    private readonly IOrderReadRepository _readRepo;

    public GetAllOrderHandler(IOrderReadRepository repo)
    {
        _readRepo = repo;
    }

    public async Task<ICollection<OrderDto>> Handle(GetAllOrderQuery request, CancellationToken cancellationToken)
    {
        var orders = await _readRepo.GetAllAsync();
        var orderDtos = orders.Select(o => new OrderDto
        {
            OrderId = o.OrderId,
            CustomerId = o.CustomerId,
            Date = o.Date,
            TotalAmount = o.TotalAmount,
            Status = o.Status,
            PaymentMethod = o.PaymentMethod,
            ShippingAddress = o.ShippingAddress,
            BillingAddress = o.BillingAddress,
            ItemsCount = o.ItemsCount,
            Notes = o.Notes
        }).ToList();

        return orderDtos;
    }
}
