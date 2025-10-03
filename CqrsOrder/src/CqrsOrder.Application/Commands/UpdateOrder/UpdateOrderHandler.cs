using CqrsOrder.Application.Interfaces;
using CqrsOrder.Domain.Entities;
using MediatR;

namespace CqrsOrder.Application.Commands.UpdateOrder;

public class UpdateOrderHandler : IRequestHandler<UpdateOrderCommand>
{
    private readonly IOrderWriteRepository _writeRepo;

    public UpdateOrderHandler(IOrderWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var entity = new Order
        {
            OrderId = request.OrderId,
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

        await _writeRepo.UpdateAsync(entity);
    }
}
