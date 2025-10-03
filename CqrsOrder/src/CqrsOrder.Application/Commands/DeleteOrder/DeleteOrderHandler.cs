using CqrsOrder.Application.Interfaces;
using CqrsOrder.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CqrsOrder.Application.Commands.DeleteOrder;

public class DeleteOrderHandler : IRequestHandler<DeleteOrderCommand>
{
    private readonly IOrderWriteRepository _writeRepo;

    public DeleteOrderHandler(IOrderWriteRepository repo)
    {
        _writeRepo = repo;
    }

    public async Task Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var entity = new Order { OrderId = request.OrderId };
        await _writeRepo.DeleteAsync(entity);
    }
}
