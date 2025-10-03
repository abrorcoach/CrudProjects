using CqrsOrder.Application.Interfaces;
using CqrsOrder.Domain.Entities;
using MediatR;

namespace CqrsOrder.Application.Commands.CreateOrder;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, int>
{
    private readonly IOrderWriteRepository _writeRepo;

    public CreateOrderHandler(IOrderWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var entity = new Order
        {
            CustomerId = request.CustomerId,
            Date = request.Date,
            TotalAmount = request.TotalAmount,
            Status = request.Status,
            PaymentMethod = request.PaymentMethod,
            ShippingAddress = request.ShippingAddress,
            BillingAddress = request.BillingAddress,
            ItemsCount = request.ItemsCount,
            Notes = request.Notes
        };

        var orderId = await _writeRepo.AddAsync(entity);
        return orderId;
    }
}